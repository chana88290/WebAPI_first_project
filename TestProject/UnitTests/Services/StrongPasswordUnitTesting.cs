using Service;

namespace TestProject
{
    public class StrongPasswordUnitTesting
    {
        // Same value as StrongPasswordScore:User in appsettings.json.
        private const int MinimumScore = 3;

        private readonly StrongPassword _strongPassword = new StrongPassword();

        [Theory]
        [InlineData("Kx9#mQ2!vLp7$wZ")]
        [InlineData("correct horse battery staple")]
        public void GetStrongPassword_StrongPassword_ReturnsAtLeastMinimumScore(string password)
        {
            // Act
            var score = _strongPassword.GetStrongPassword(password);

            // Assert
            Assert.True(score >= MinimumScore);
        }

        [Theory]
        [InlineData("123456")]
        [InlineData("password")]
        [InlineData("abc")]
        [InlineData("")]
        public void GetStrongPassword_WeakPassword_ReturnsBelowMinimumScore(string password)
        {
            // Act
            var score = _strongPassword.GetStrongPassword(password);

            // Assert
            Assert.True(score < MinimumScore);
        }
    }
}
