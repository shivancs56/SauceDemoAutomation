using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;

namespace SauceDemoAutomation
{
    public class LoginTests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
           
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl("https://www.saucedemo.com");
        }

        [Test]
        public void Test_Login_Is_Successful()
        {
            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");

            
            driver.FindElement(By.Id("password")).SendKeys("secret_sauce");

            
            driver.FindElement(By.Id("login-button")).Click();

            
            bool isLoggedIn = driver.FindElement(By.ClassName("title")).Displayed;
            Assert.IsTrue(isLoggedIn, "Login successful nahi hua!");
        }

        [TearDown]
        public void CloseBrowser()
        {
          
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
        }
    }
}