using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using static System.Net.WebRequestMethods;


namespace Selenium_Waits_Excercise
{
    
    public class ImplicitWait
    {

        [TestFixture]

        public class ImplicitWaitTests
        {
            IWebDriver driver;

            [SetUp]
            public void Setup()
            {
                var chromeDriverPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "'D:\\My Documents\\QA\\Front-End-Test-Automation\\SeleniumWait-Excercise\\Selenium Waits Excercise\\Selenium Waits Excercise\\bin\\Debug\\net10.0\\chromedriver.exe");
                driver = new ChromeDriver(chromeDriverPath);
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                driver.Url = "http://practice.bpbonline.com/";

            }

            [Test, Order(1)]
            public void SearchProduct_Keybouard_ShouldAddToCart()
            {
                driver.FindElement(By.Name("keywords")).SendKeys("keyboard");
                driver.FindElement(By.XPath("//input[@title= ' Quick Find ']")).Click();
                driver.FindElement(By.LinkText("Buy Now")).Click();
                Assert.That(driver.PageSource, Does.Contain("Microsoft Internet Keyboard"), "Product Not Found");
            }

            [TearDown]

            public void TearDown()
            {
                driver.Dispose();
            }
        }

        

        
    }
}
