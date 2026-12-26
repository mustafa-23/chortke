using System;
using System.Collections.Generic;
using System.Text;

namespace Chortke.UI.Common
{
	public static class ExceptionExtensions
	{
		public static string Translate(this Exception ex)
		{
			if (ex is ArgumentNullException nullEx)
			{
				return $"{nullEx.ParamName} خالی می باشد.";
			}
			else
				return ex.Message;
		}
	}
}
