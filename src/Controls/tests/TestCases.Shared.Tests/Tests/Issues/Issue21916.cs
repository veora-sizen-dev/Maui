using System;
using NUnit.Framework;
using UITest.Appium;
using UITest.Core;

namespace Microsoft.Maui.TestCases.Tests.Issues
{
	public class Issue21916 : _IssuesUITest
	{
		public Issue21916(TestDevice testDevice) : base(testDevice)
		{
		}

		public override string Issue => "Page and control Unloaded events firing on iOS when navigating to another page"; 
		
		[Test]
		[ShardedTestCategory(UITestCategories.Shell, shard: 1)]
		public void Shell_Issue21916()
		{
			App.WaitForElement("NavigateToNewPage").Click();
			App.WaitForElementTillPageNavigationSettled("NavigateToMainPage").Click();
			App.WaitForElementTillPageNavigationSettled("NavigateToNewPage");
			// The Android renderer and handler produce different lifecycle output after returning.
			VerifyScreenshot(this.IsAndroidShellRenderer() ? $"{nameof(Shell_Issue21916)}_ShellRenderer" : null,
				retryTimeout: TimeSpan.FromSeconds(2));
		}
	}
}