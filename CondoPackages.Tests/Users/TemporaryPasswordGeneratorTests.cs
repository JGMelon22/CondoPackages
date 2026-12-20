using CondoPackages.Web.Services.Users;

namespace CondoPackages.Tests.Users;

public class TemporaryPasswordGeneratorTests
{
    private const string Ambiguous = "0O1lI";
    private readonly TemporaryPasswordGenerator generator = new();

    [Test]
    public void Should_MeetPasswordPolicy_When_Generated()
    {
        for (var i = 0; i < 200; i++)
        {
            // Act
            var password = generator.Generate();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(password, Has.Length.EqualTo(TemporaryPasswordGenerator.Length));
                Assert.That(password.Any(char.IsUpper), Is.True);
                Assert.That(password.Any(char.IsLower), Is.True);
                Assert.That(password.Any(char.IsDigit), Is.True);
                Assert.That(password.Any(c => !char.IsLetterOrDigit(c)), Is.True);
                Assert.That(password.IndexOfAny(Ambiguous.ToCharArray()), Is.EqualTo(-1));
            });
        }
    }

    [Test]
    public void Should_GenerateDifferentPasswords_When_CalledRepeatedly()
    {
        // Act
        var passwords = Enumerable.Range(0, 100)
            .Select(_ => generator.Generate())
            .ToHashSet();

        // Assert
        Assert.That(passwords, Has.Count.EqualTo(100));
    }
}
