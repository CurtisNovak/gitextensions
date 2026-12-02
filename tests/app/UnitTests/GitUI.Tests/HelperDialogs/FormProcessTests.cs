using GitUI.HelperDialogs;

namespace GitUITests.HelperDialogs;

[Apartment(ApartmentState.STA)]
public class FormProcessTests
{
    [TestCase(0, 0, 1920, 1040, 660, 320)]
    [TestCase(-1920, 100, 1920, 1040, -1260, 420)]
    [TestCase(1920, -200, 1600, 900, 2420, 50)]
    public void CenterOnWorkingArea_should_center_on_the_specified_display(int left, int top, int width, int height, int expectedX, int expectedY)
    {
        using Form form = new()
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(50, 50),
            Size = new Size(600, 400)
        };

        FormProcess.CenterOnWorkingArea(form, new Rectangle(left, top, width, height));

        form.Location.Should().Be(new Point(expectedX, expectedY));
        form.Size.Should().Be(new Size(600, 400));
        form.StartPosition.Should().Be(FormStartPosition.Manual);
    }

    [Test]
    public void CenterOnWorkingArea_should_fit_an_oversized_window_to_the_display()
    {
        using Form form = new()
        {
            Size = new Size(2000, 1200)
        };

        FormProcess.CenterOnWorkingArea(form, new Rectangle(-1280, 20, 1280, 700));

        form.Location.Should().Be(new Point(-1280, 20));
        form.Size.Should().Be(new Size(1280, 700));
    }
}
