namespace ModelExtractor.Models.Parser
{
	/// <summary>
	/// A parsed leaf, representing a value
	/// </summary>
	public class ParsedLeaf : IParsedItem
	{
		/// <summary>
		/// The declared C# type of the leaf
		/// </summary>
		public string Type { get; set; }
		/// <summary>
		/// Name of the node
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// Main constructor
		/// </summary>
		/// <param name="type"></param>
		/// <param name="name"></param>
		/// <param name="value"></param>
		public ParsedLeaf(string type, string name)
		{
			Type = type;
			Name = name;
		}

		/// <summary>
		/// Copy constructor
		/// </summary>
		/// <param name="other"></param>
		public ParsedLeaf(ParsedLeaf other)
		{
			Type = other.Type;
			Name = other.Name;
		}

		/// <summary>
		/// Tostring override
		/// </summary>
		/// <returns></returns>
		public override string? ToString()
		{
			return $"{Type} {Name}";
		}

		/// <summary>
		/// Clone this item
		/// </summary>
		/// <returns></returns>
		public IParsedItem Clone() => new ParsedLeaf(this);
	}
}
