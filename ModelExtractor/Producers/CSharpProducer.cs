using ModelExtractor.Models;
using ModelExtractor.Models.Parser;
using System.Text;

namespace ModelExtractor.Producers
{
	/// <summary>
	/// A producer to create C# files
	/// </summary>
	public class CSharpProducer : IProducer
	{
		/// <summary>
		/// Name of the parser
		/// </summary>
		public string Name { get; } = "CSharpProducer";
		/// <summary>
		/// File extension of the parser
		/// </summary>
		public string Extension { get; } = "cs";

		/// <summary>
		/// Produce files from a list of parsed content
		/// </summary>
		/// <param name="items"></param>
		/// <returns></returns>
		public List<ResultFile> Produce(List<IParsedItem> items)
		{
			var results = new List<ResultFile>();

			foreach (var item in items)
			{
				var sb = new StringBuilder();
				sb.AppendLine("// This document is auto generated!");
				switch (item)
				{
					case ParsedClass p:
						sb.AppendLine(GenerateBlock(p, 0));
						break;
					case ParsedEnum p:
						sb.AppendLine(GenerateBlock(p, 0));
						break;
					default:
						throw new Exception("Invalid parse object to produce!");
				}

				results.Add(new ResultFile(item.Name, sb.ToString()));
			}

			return results;
		}

		private string GenerateBlock(ParsedClass item, int indent = 0)
		{
			var sb = new StringBuilder();

			sb.AppendLine($"{new string('\t', indent)}public class {item.Name}");
			sb.AppendLine($"{new string('\t', indent)}{{");
			foreach (var child in item.Items)
			{
				if (child is ParsedClass branch)
					sb.AppendLine($"{GenerateBlock(branch, indent + 1)}");
				else if (child is ParsedProperty leaf)
					sb.AppendLine($"{new string('\t', indent + 1)}public {leaf.Type} {leaf.Name} {{ get; set; }}");
			}
			sb.AppendLine($"{new string('\t', indent)}}}");

			return sb.ToString();
		}

		private string GenerateBlock(ParsedEnum item, int indent = 0)
		{
			var sb = new StringBuilder();

			sb.AppendLine($"{new string('\t', indent)}public enum {item.Name}");
			foreach(var value in item.Values)
				sb.AppendLine($"{new string('\t', indent + 1)}{value},");
			sb.AppendLine($"{new string('\t', indent)}}}");

			return sb.ToString();
		}
	}
}
