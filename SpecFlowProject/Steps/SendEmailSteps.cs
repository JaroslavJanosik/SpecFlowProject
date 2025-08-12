using SpecFlowProject.PageObjects;
using SpecFlowProject.TestSupport;

namespace SpecFlowProject.Steps;

[Binding]
public class SendEmailSteps
{
    private readonly TestConfig _testConfig;
    private readonly HomePage _homePage;
    private readonly LoginPage _loginPage;
    private readonly GmailClient _gmailClient;

    private readonly string _emailSubject = $"Test Email {DateTime.UtcNow:yyyyMMddHHmmss}";

    private readonly string _fileUploadPath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        "TestData",
        "attachment.txt"
    );

    private const string EmailBody = "Hi,\n\nthis is a test email.\n\nKind Regards\n\nJaroslav";

    public SendEmailSteps(Driver driver)
    {
        _testConfig = TestConfig.Load("test.settings.json");
        // _gmailClient = new GmailClient();
        _loginPage = new LoginPage(driver);
        _homePage = new HomePage(driver);
    }

    // ────────────────────────────────
    // GIVEN
    // ────────────────────────────────
    [Given(@"the user is logged into the application")]
    public async Task GivenTheUserIsLoggedIntoTheApplication()
    {
        await _loginPage.Open(_testConfig.BaseUrl!);
        await _loginPage.CheckThatLoginPageIsLoaded();
        await _loginPage.LoginToEmail(_testConfig.Username!, _testConfig.Password!);
        await _homePage.CheckThatHomePageIsLoaded();
    }

    // ────────────────────────────────
    // WHEN
    // ────────────────────────────────
    [When(@"the user sends an email with an attachment")]
    public async Task WhenTheUserSendsAnEmailWithAnAttachment()
    {
        await _homePage.ClickOnComposeEmailButton();
        await _homePage.CheckThatModalWindowIsOpen();
        await _homePage.FillInEmailFields(_testConfig.RecipientEmail!, _emailSubject, EmailBody);
        await _homePage.AddAttachment(_fileUploadPath);
        await _homePage.ClickOnSendEmailButton();
    }

    // ────────────────────────────────
    // THEN
    // ────────────────────────────────
    [Then(@"the email should be sent successfully")]
    public async Task ThenTheEmailShouldBeSentSuccessfully()
    {
        await _homePage.CheckThatEmailWasSent(_testConfig.RecipientEmail!, _emailSubject);
        await _homePage.CheckThatModalWindowIsClosed();
        await _homePage.CheckThatEmailNotificationIsVisible();
        await _homePage.ClickOnSentButton();
        await _homePage.CheckThatSentEmailsListIsVisible();
        _homePage.AssertThatEmailIsPresentInList(_testConfig.RecipientEmail!, _emailSubject);
        await _homePage.LogOut();
        await _loginPage.CheckThatLoginPageIsLoaded();
    }

    [Then(@"the recipient should receive the email")]
    public async Task ThenTheRecipientShouldReceiveTheEmail()
    {
        // Configure your own Gmail account for testing and update the gmail.credentials.json
        // test.settings.json file accordingly.
        // await _gmailClient.CheckThatEmailWasReceivedAsync(_testConfig.UserEmail!, _emailSubject, 60);
    }
}