using System;

namespace Chortke.UI.Common
{
	public interface ITrackable
	{
		public DateTime CreateDate { get; set; }
	}
	public interface IStorable
	{
		string Save();
		void Restore(string text);
	}
}
