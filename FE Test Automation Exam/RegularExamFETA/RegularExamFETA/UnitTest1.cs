using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace RegularExamFETA
{
    [TestFixture]
    public class Tests
    {
        protected IWebDriver driver;
        private static readonly string baseUrl = "http://144.91.123.158:100";
        private static string lastCreatedSpoilTitle = string.Empty;
        private static string lastCreatedSpoilDescription = string.Empty;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("--headless=new");
            chromeOptions.AddArgument("--window-size=1920,1080");
            chromeOptions.AddUserProfilePreference("credentials_enable_service", false);
            chromeOptions.AddUserProfilePreference("profile.password_manager_enabled", false);

            driver = new ChromeDriver(chromeOptions);
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            driver.Navigate().GoToUrl($"{baseUrl}/User/Login");
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var usernameField = wait.Until(drv => drv.FindElement(By.Id("username")));
            driver.FindElement(By.Id("username")).SendKeys("Stefan");
            driver.FindElement(By.Id("password")).SendKeys("stef123");
            var loginButton = driver.FindElement(By.XPath("//button[@type='submit']"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", loginButton);
        }
        
            [Test, Order(1)]
            public void CreateStorySpoilerWithInvalidDataTest()
            {

            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            
            var createButton = driver.FindElement(By.XPath("//a[@href='/Story/Add']"));
            js.ExecuteScript("arguments[0].click();", createButton);

            
            var titleInput = driver.FindElement(By.Id("title"));
            var descriptionInput = driver.FindElement(By.Id("description"));

            titleInput.Clear();
            descriptionInput.Clear();

           
            var submitButton = driver.FindElement(By.XPath("//button[@type='submit']"));
            js.ExecuteScript("arguments[0].click();", submitButton);

           
            Assert.That(driver.Url, Does.Contain("/Story/Add"));

            
            var mainErrorMessage = driver.FindElement(By.CssSelector(".text-info.field-validation-error"));
            Assert.That(mainErrorMessage.Displayed, Is.True, "Main error message should be displayed.");
            Assert.That(mainErrorMessage.Text, Does.Contain("The Title field is required"), "Error message text is incorrect.");
        }
            

        

        [Test, Order(2)]
        public void CreateRandomStorySpoilerTest()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            
            var createButton = driver.FindElement(By.XPath("//a[@href='/Story/Add']"));
            js.ExecuteScript("arguments[0].click();", createButton);

            
            lastCreatedSpoilTitle = "Title_" + GenerateRandomString(6);
            lastCreatedSpoilDescription = "Desc_" + GenerateRandomString(12);

            var titleInput = driver.FindElement(By.Id("title"));
            var descriptionInput = driver.FindElement(By.Id("description"));

            titleInput.Clear();
            titleInput.SendKeys(lastCreatedSpoilTitle);

            descriptionInput.Clear();
            descriptionInput.SendKeys(lastCreatedSpoilDescription);

         
            var submitButton = driver.FindElement(By.XPath("//button[@type='submit']"));
            js.ExecuteScript("arguments[0].click();", submitButton);


            Assert.That(driver.Url, Is.EqualTo($"{baseUrl}/"));



            var createdTitleElement = driver.FindElement(By.XPath($"//h2[@class='display-4' and text()='{lastCreatedSpoilTitle}']"));
            Assert.That(createdTitleElement.Displayed, Is.True);
            Assert.That(createdTitleElement.Text, Is.EqualTo(lastCreatedSpoilTitle)); 
        }

        [Test, Order(3)]
        public void EditLastCreatedStorySpoilerTitleTest()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            driver.Navigate().GoToUrl(baseUrl);

            var editButton = driver.FindElement(By.XPath($"//h2[contains(text(),'{lastCreatedSpoilTitle}')]/parent::div//a[text()='Edit']"));

            Actions actions = new Actions(driver);
            actions.MoveToElement(editButton).Click().Perform();

            string updatedTitle = lastCreatedSpoilTitle + "_Updated";

            var titleInput = driver.FindElement(By.Id("title"));
            titleInput.Clear();
            titleInput.SendKeys(updatedTitle);

            lastCreatedSpoilTitle = updatedTitle;

            var submitButton = driver.FindElement(By.XPath("//button[@type='submit']"));
            js.ExecuteScript("arguments[0].click();", submitButton);

            Assert.That(driver.Url, Does.Not.Contain("/Story/Edit"), "Browser should navigate back to the Home page after submission.");

            var updatedTitleElement = driver.FindElement(By.XPath($"//h2[@class='display-4' and text()='{updatedTitle}']"));
            Assert.That(updatedTitleElement.Displayed, Is.True, "The updated story spoiler title should be displayed on the Home page.");
            Assert.That(updatedTitleElement.Text, Is.EqualTo(updatedTitle), "The displayed title should match the newly updated title.");
        }

        [Test, Order(4)]
        public void DeleteLastCreatedStorySpoilerTest()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            driver.Navigate().GoToUrl(baseUrl);

            CreateRandomStorySpoilerTest();

            var allTitles = driver.FindElements(By.XPath("//h2[@class='display-4']"));
            Assert.That(allTitles.Count, Is.GreaterThan(0));

            int initialCount = allTitles.Count;
            string titleToDelete = allTitles.Last().Text.Trim();

            var allDeleteButtons = driver.FindElements(By.XPath(
                "//a[contains(translate(@href, 'DELETE', 'delete'), 'delete') or contains(translate(text(), 'DELETE', 'delete'), 'delete')]"
            ));

            Assert.That(allDeleteButtons.Count, Is.GreaterThan(0));

            var lastDeleteButton = allDeleteButtons.Last();

            Actions actions = new Actions(driver);
            actions.MoveToElement(lastDeleteButton).Perform();

            try
            {
                lastDeleteButton.Click();
            }
            catch
            {
                js.ExecuteScript("arguments[0].click();", lastDeleteButton);
            }

            if (driver.Url.Contains("/Story/Delete") || driver.Url.Contains("/delete"))
            {
                var confirmBtns = driver.FindElements(By.XPath("//button[@type='submit'] | //input[@type='submit']"));
                if (confirmBtns.Count > 0)
                {
                    js.ExecuteScript("arguments[0].click();", confirmBtns.First());
                }
                else
                {
                    driver.Navigate().GoToUrl(baseUrl);
                }
            }

            if (!driver.Url.Equals($"{baseUrl}/") && !driver.Url.Equals(baseUrl))
            {
                driver.Navigate().GoToUrl(baseUrl);
            }

            var remainingTitles = driver.FindElements(By.XPath("//h2[@class='display-4']"));
            Assert.That(remainingTitles.Count, Is.EqualTo(initialCount - 1));

            if (remainingTitles.Count > 0)
            {
                var newLastTitle = remainingTitles.Last().Text.Trim();
                Assert.That(newLastTitle, Is.Not.EqualTo(titleToDelete));
            }
        }

        [Test, Order(5)]
        public void TryТoEditNonExistentStorySpoilerTest()
        {
            driver.Navigate().GoToUrl(baseUrl);

            string invalidId = "invalid-spoiler-id-asbc3414";
            string editUrl = $"{baseUrl}/Story/Edit?storyId={invalidId}";
            driver.Navigate().GoToUrl(editUrl);

            var bodyElement = driver.FindElement(By.TagName("body"));

            Assert.That(bodyElement.Displayed, Is.True);
            Assert.That(bodyElement.Text, Does.Contain("No such spoiler!"));
        }

        [Test, Order(6)]
        public void TryТoDeleteNonExistentStorySpoilerTest()
        {
            {
                driver.Navigate().GoToUrl(baseUrl);

                string invalidId = "invalid-spoiler-id-dbig1245";
                string deleteUrl = $"{baseUrl}/Story/Delete?storyId={invalidId}";
                driver.Navigate().GoToUrl(deleteUrl);

                var bodyElement = driver.FindElement(By.TagName("body"));

                Assert.That(bodyElement.Displayed, Is.True);
                Assert.That(bodyElement.Text, Does.Contain("No such spoiler!"));
            }
        }

        private static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Range(0, length)
                .Select(_ => chars[random.Next(chars.Length)])
                .ToArray());
        }

        private void AcceptAlertIfPresent()
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));
                wait.Until(drv =>
                {
                    try
                    {
                        drv.SwitchTo().Alert();
                        return true;
                    }
                    catch (NoAlertPresentException)
                    {
                        return false;
                    }
                });

                driver.SwitchTo().Alert().Accept();
            }
            catch (WebDriverTimeoutException)
            {
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}
