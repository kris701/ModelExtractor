namespace ModelExtractor.Models.Parser
{
	/// <summary>
	/// A parsed enum
	/// </summary>
	public class ParsedEnum : IParsedItem
	{
		/// <summary>
		/// Name of the node
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// Items under this branch
		/// </summary>
		public List<string> Values { get; set; }

		/// <summary>
		/// Main constructor
		/// </summary>
		/// <param name="name"></param>
		/// <param name="values"></param>
		public ParsedEnum(string name, List<string> values)
		{
			Name = name;
			Values = values;
		}

		/// <summary>
		/// Copy constructor
		/// </summary>
		/// <param name="other"></param>
		public ParsedEnum(ParsedEnum other)
		{
			Name = other.Name;
			Values = new List<string>();
			foreach (var item in other.Values)
				Values.Add(item);
		}

		/// <summary>
		/// Tostring override
		/// </summary>
		/// <returns></returns>
		public override string? ToString()
		{
			return $"enum {Name} [{Values.Count} values]";
		}

		/// <summary>
		/// Clone this item
		/// </summary>
		/// <returns></returns>
		public IParsedItem Clone() => new ParsedEnum(this);
	}
}
