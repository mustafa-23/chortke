using Chortke.Common;
using Chortke.Data;
using Chortke.Models;
using Chortke.UI.Common;
using DevExpress.Mvvm.DataAnnotations;
using Moonlight;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Chortke.UI.ViewModels;

public class ArticlesViewModel : ViewModel<ArticlesViewModel>
{
	#region Props
	public ObservableCollection<ArticleModel> Articles { get; } = [];
	public ObservableCollection<DateTime> ArticlesDate { get; } = [];
	public virtual long TotalDebit { get; set; }
	public virtual long TotalCredit { get; set; }
	public virtual DateTime? SelectedDate { get; set; }
	public virtual string FilterString { get; set; }

	public Filter Filter { get; } = new(); 
	#endregion

	public ArticlesViewModel()
	{
		var now = DateTime.Now;
		Filter.FromDate = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
		Filter.ToDate = new DateTime(now.Year, now.Month, now.Day, 23, 59, 59);
	}

	#region Commands
	public void Search()
	{
		SelectedDate = null;
		UpdateFilterString();
		GetArticlesAsync(Filter);
	}
	[AsyncCommand]
	public async Task FillArticlesDate()
	{
		IsLoading = true;
		try
		{
			ArticlesDate.Reset(await DBHandler.ArticleHandler.GetArticlesDateOnly());
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
		finally
		{
			IsLoading = false;
		}
	}
	#endregion

	#region Methods
	private void UpdateDebitAndCredit()
	{
		TotalCredit = Articles.Where(x => x.IsCredit).Sum(x => x.Amount);
		TotalDebit = Articles.Where(x => x.IsDebit).Sum(x => x.Amount);
	}
	private void UpdateFilterString()
	{
		StringBuilder sb = new();
		if (Filter.FromDate.HasValue)
			sb.Append($" از {Filter.FromDate.Value.ToShamsiString()} ");
		if (Filter.ToDate.HasValue)
			sb.Append($" تا {Filter.ToDate.Value.ToShamsiString()} ");
		if (!string.IsNullOrEmpty(Filter.Description))
			sb.Append($" شامل '{Filter.Description}' ");
		FilterString = sb.ToString();
	}
	private async void GetArticlesAsync(Filter filter)
	{
		if (IsLoading) return;

		IsLoading = true;
		var result = await DBHandler.ArticleHandler.GetArticlesAsync(filter);
		var mappedResult = result.OrderBy(x => x.CreateDate).Map<Article, ArticleModel>((s, d) => d.Book = BookRepository.Instance.GetBook(((Article)s).BookId));
		Articles.Reset(mappedResult);
		UpdateDebitAndCredit();
		IsLoading = false;
	}
	#endregion

	#region PropertyChanged Methods
	protected void OnSelectedDateChanged(DateTime? oldValue)
	{
		if (SelectedDate == null)
			return;
		GetArticlesAsync(new Filter
		{
			FromDate = SelectedDate?.Date,
			ToDate = SelectedDate?.Date.AddDays(1).Subtract(TimeSpan.FromSeconds(1))
		});
	}
	#endregion
}
