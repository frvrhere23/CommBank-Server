using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;

namespace CommBank.Tests;

public class GoalControllerTests
{
    private readonly FakeCollections collections;

    public GoalControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async void GetAll()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get();

        // Assert
        var index = 0;
        foreach (Goal goal in result)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(goals[index].Id, goal.Id);
            Assert.Equal(goals[index].Name, goal.Name);
            index++;
        }
    }

    [Fact]
    public async void Get()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get(goals[0].Id!);

        // Assert
        Assert.IsAssignableFrom<Goal>(result.Value);
        Assert.Equal(goals[0], result.Value);
        Assert.NotEqual(goals[1], result.Value);
    }

    // This is the [Fact] attribute. It tells the computer that this is a "Test" it should run.
    [Fact]
    // "public" means everyone can see this test.
    // "async void" means this test can run without stopping other things from happening! 
    public async void GetForUser()
    {
        // --- 🏗️ STEP 1: ARRANGE (SETTING UP THE STAGE) ---
        
        // This line gets our fake "Goal" list from the collection.
        // Think of it like getting a deck of cards to play with.
        var goals = collections.GetGoals();
        
        // This line gets our fake "User" list.
        var users = collections.GetUsers();
        
        // This is where we create a "Fake Service."
        // We give it the list of goals we want it to "pretend" to use.
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        
        // We do the same for the Users.
        IUsersService usersService = new FakeUsersService(users, users[0]);
        
        // Now, we create our "GoalController" (the brain of this feature).
        // We hand it the fake services we just made.
        GoalController controller = new(goalsService, usersService);

        // --- 🎬 STEP 2: ACT (RUNNING THE CODE) ---
        
        // This sets up a "Fake Browser Context." 
        // It tells the controller to act as if a browser is talking to it right now.
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        
        // This is the main part! We ask the controller to "Get goals for User 0."
        // "goals[0].UserId!" pulls out the ID of the first goal in our list.
        // "await" means we wait for the controller to finish getting the data.
        var result = await controller.GetForUser(goals[0].UserId!);

        // --- ✅ STEP 3: ASSERT (CHECKING IF IT WORKED) ---
        
        // This line checks if "result" actually came back with something.
        // If it's null (empty), the test will FAIL! ❌
        Assert.NotNull(result);

        // This is a loop. It goes through every "goal" inside our "result."
        foreach (Goal goal in result!)
        {
            // "Assert.IsAssignableFrom<Goal>(goal)" checks if each item is really a "Goal" object.
            Assert.IsAssignableFrom<Goal>(goal);
            
            // This is the most important part!
            // We check if the UserId of the goal we got matches the ID we asked for.
            // If they match, the test PASSES! ✅
            Assert.Equal(goals[0].UserId, goal.UserId);
        }
    }
}