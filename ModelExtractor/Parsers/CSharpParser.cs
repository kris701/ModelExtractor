using ModelExtractor.Models.Parser;
using System.Text.RegularExpressions;

namespace ModelExtractor.Parsers
{
	/// <summary>
	/// Simple C# const file parser.
	/// </summary>
	public class CSharpParser
	{
		private static readonly Regex _propertyRegex = new Regex("public (.*?) (.*?) {", RegexOptions.Compiled);
		private static readonly Regex _className = new Regex("class (.*)", RegexOptions.Compiled);
		private static readonly Regex _enumRegex = new Regex("enum (.*)", RegexOptions.Compiled);

		/// <summary>
		/// Given a file, read it and parse it into <seealso cref="IParsedItem"/> nodes
		/// </summary>
		/// <param name="file"></param>
		/// <returns></returns>
		public List<IParsedItem> ParseFile(string file)
		{
			var lines = File.ReadAllLines(file);
			var parsed = ParseLines(lines);
			return parsed;
		}

		private List<string[]> CaptureBracedObjects(string[] lines, HashSet<int> capturedArea)
		{
			var captures = new List<string[]>();

			var isCapturing = false;
			var fromLine = 0;
			var indent = 0;
			for (int i = 0; i < lines.Length; i++)
			{
				if (!isCapturing && (lines[i].Contains("class") || lines[i].Contains("enum")))
				{
					fromLine = i;
					isCapturing = true;
				}
				if (isCapturing && lines[i].Contains('{'))
					indent++;
				if (isCapturing && lines[i].Contains('}'))
					indent--;
				if (isCapturing && fromLine != i && indent == 0)
				{
					captures.Add(lines[fromLine..(i + 1)]);
					isCapturing = false;
				}
				if (isCapturing)
					capturedArea.Add(i);
			}

			return captures;
		}

		private List<IParsedItem> ParseLines(string[] lines)
		{
			var result = new List<IParsedItem>();
			var capturedArea = new HashSet<int>();

			var bracedObjects = CaptureBracedObjects(lines, capturedArea);
			foreach (var bracedObject in bracedObjects)
			{
				var classMatch = _className.Match(bracedObject[0]);
				if (classMatch.Success && classMatch.Groups.Count > 1)
					result.AddRange(new ParsedClass(TrimClassName(classMatch.Groups[1].Value.Trim()), ParseLines(bracedObject[1..])));
				else
				{
					var enumMatch = _enumRegex.Match(bracedObject[0]);
					if (enumMatch.Success && enumMatch.Groups.Count > 1)
						result.Add(new ParsedEnum(TrimClassName(enumMatch.Groups[1].Value.Trim()), ExtractEnumValues(bracedObject[1..])));
				}
			}

			for (int i = 0; i < lines.Length; i++)
			{
				if (capturedArea.Contains(i))
					continue;
				var propertyMatch = _propertyRegex.Match(lines[i]);
				if (propertyMatch.Success && propertyMatch.Groups.Count > 2)
				{
					result.Add(new ParsedProperty(
						propertyMatch.Groups[1].Value.Trim(),
						propertyMatch.Groups[2].Value.Trim()));
				}
			}

			return result;
		}

		private string TrimClassName(string str)
		{
			if (str.Contains(':'))
				return str.Substring(0, str.IndexOf(':')).Trim();
			return str.Trim();
		}

		private List<string> ExtractEnumValues(string[] bracedObject)
		{
			var str = string.Join(' ', bracedObject[1..]);
			str = str.Replace("{", "");
			str = str.Replace("}", "");
			var split = str.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

			return split.ToList();
		}
	}
}
