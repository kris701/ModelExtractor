namespace ModelExtractor.Models.Parser
{
	/// <summary>
	/// A parsed class containing multiple subitems
	/// </summary>
	public class ParsedClass : IParsedItem
	{
		/// <summary>
		/// Name of the node
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// Items under this branch
		/// </summary>
		public List<IParsedItem> Items { get; set; }

		/// <summary>
		/// Main constructor
		/// </summary>
		/// <param name="name"></param>
		/// <param name="items"></param>
		public ParsedClass(string name, List<IParsedItem> items)
		{
			Name = name;
			Items = items;
		}

		/// <summary>
		/// Copy constructor
		/// </summary>
		/// <param name="other"></param>
		public ParsedClass(ParsedClass other)
		{
			Name = other.Name;
			Items = new List<IParsedItem>();
			foreach (var item in other.Items)
				Items.Add(item.Clone());
		}

		/// <summary>
		/// Tostring override
		/// </summary>
		/// <returns></returns>
		public override string? ToString()
		{
			return $"class {Name} [{Items.Count} nodes]";
		}

		/// <summary>
		/// Clone this item
		/// </summary>
		/// <returns></returns>
		public IParsedItem Clone() => new ParsedClass(this);
	}
}
