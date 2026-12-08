namespace ModelExtractor.Models.Parser
{
	/// <summary>
	/// A parsed property
	/// </summary>
	public class ParsedProperty : IParsedItem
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
		public ParsedProperty(string type, string name)
		{
			Type = type;
			Name = name;
		}

		/// <summary>
		/// Copy constructor
		/// </summary>
		/// <param name="other"></param>
		public ParsedProperty(ParsedProperty other)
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
		public IParsedItem Clone() => new ParsedProperty(this);
	}
}
