using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using Questlog.Models;
using Questlog.Services;

namespace Questlog.Tests
{
    public class GameLibraryServiceTests
    {
        [Fact]
        public void SaveLibrary_ShouldReturnTrue_WhenStorageSavesSuccessfully()
        {
            // Arrange
            var fakeStorage = new FakeGameStorage();
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);
            // Act
            Assert.True(service.LoadLibrary());
            var result = service.SaveLibrary();
            // Assert
            Assert.True(result);
        }

        [Fact]
        public void SaveLibrary_ReturnsFalse_WhenLibraryNotLoaded()
        {
            var fakeStorage = new FakeGameStorage();
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);

            Assert.False(service.SaveLibrary());

        }
        [Fact]
        public void SaveLibrary_ReturnsFalse_WhenStorageFails()
        {
            var fakeStorage = new FakeGameStorage { SaveResult = false };
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);

            Assert.True(service.LoadLibrary());
            Assert.False(service.SaveLibrary()); 
        }
    }
}
