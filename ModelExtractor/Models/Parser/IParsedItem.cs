using ToolsSharp.Interfaces;

namespace ModelExtractor.Models.Parser
{
	/// <summary>
	/// A general parsed item
	/// </summary>
	public interface IParsedItem : IGenericClonable<IParsedItem>
	{
		/// <summary>
		/// Name of the node
		/// </summary>
		public string Name { get; set; }
	}
}
