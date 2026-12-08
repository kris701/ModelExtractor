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

		/// <summary>
		/// Given a file, read it and parse it into <seealso cref="IParsedItem"/> nodes
		/// </summary>
		/// <param name="file"></param>
		/// <returns></returns>
		public List<ParsedBranch> ParseFile(string file)
		{
			var lines = File.ReadAllLines(file);
			var parsed = ParseLines(lines);
			var asCorrect = new List<ParsedBranch>();
			foreach (var item in parsed)
				if (item is ParsedBranch branch)
					asCorrect.Add(branch);
			return asCorrect;
		}

		private List<string[]> CaptureClasses(string[] lines, HashSet<int> capturedArea)
		{
			var captures = new List<string[]>();

			var isCapturing = false;
			var fromLine = 0;
			var indent = 0;
			for (int i = 0; i < lines.Length; i++)
			{
				if (!isCapturing && lines[i].Contains("class"))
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

			var staticClasses = CaptureClasses(lines, capturedArea);
			foreach (var staticClass in staticClasses)
			{
				var match = _className.Match(staticClass[0]);
				if (match.Success && match.Groups.Count > 1)
					result.AddRange(new ParsedBranch(match.Groups[1].Value.Trim(), ParseLines(staticClass[1..])));
			}

			for (int i = 0; i < lines.Length; i++)
			{
				if (capturedArea.Contains(i))
					continue;
				var match = _propertyRegex.Match(lines[i]);
				if (match.Success && match.Groups.Count > 2)
				{
					result.Add(new ParsedLeaf(
						match.Groups[1].Value.Trim(),
						match.Groups[2].Value.Trim()));
				}
			}

			return result;
		}
	}
}
