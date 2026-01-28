namespace MyFitnessBuddy.ViewModel
{
	public interface IDialogService
	{
		void ShowMessage(string message);
		bool Confirm(string message, string title);
	}
}