using System;
namespace FrontendMVC.ViewModels
{
	public class IndexViewModel
	{
		public IndexViewModel()
		{
		}

		public string Query { get; set; }
		public IEnumerable<string> Results { get; set; } = new List<string>();

    }
}

