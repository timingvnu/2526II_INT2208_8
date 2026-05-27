namespace CS2045.Tests
{
    [TestClass]
    public sealed class CreditServiceTest
    {
        [TestMethod]
        public void CreditService_Review_AgeBVATest()
        {
            Assert.AreEqual("Invalid Input", CreditService.Review(17, 252, 575, 'C'));
            Assert.AreEqual("Invalid Input", CreditService.Review(66, 252, 575, 'C'));
        }

        [TestMethod]
        public void CreditService_Review_IncomeBVATest()
        {
            Assert.AreEqual("Invalid Input", CreditService.Review(23, 4.9, 575, 'C'));
            Assert.AreEqual("Invalid Input", CreditService.Review(23, 500.1, 575, 'C'));
        }

        [TestMethod]
        public void CreditService_Review_CreditScoreBVATest()
        {
            Assert.AreEqual("Invalid Input", CreditService.Review(23, 252, 299, 'C'));
            Assert.AreEqual("Invalid Input", CreditService.Review(23, 252, 851, 'C'));
        }

        [TestMethod]
        public void CreditService_Review_EmploymentBVATest()
        {
            Assert.AreEqual("Invalid Input", CreditService.Review(23, 252, 575, 'X'));
        }

        [TestMethod]
        public void CreditService_Review_RulesTest()
        {
            Assert.AreEqual("REJECT", CreditService.Review(18, 5, 300, 'C'));
            Assert.AreEqual("APPROVE", CreditService.Review(65, 500, 850, 'C'));
            Assert.AreEqual("MANUAL REVIEW", CreditService.Review(23, 15, 600, 'F'));
            Assert.AreEqual("REJECT", CreditService.Review(23, 7, 575, 'F'));
            Assert.AreEqual("REJECT", CreditService.Review(23, 7, 550, 'C'));
            Assert.AreEqual("MANUAL REVIEW", CreditService.Review(23, 7, 750, 'C'));
        }
    }
}
