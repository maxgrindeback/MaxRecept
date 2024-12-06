using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using MaxRecept.Application.Services;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Models;
using MaxRecept.Domain.Repositories;
using Moq;
using Xunit;

namespace MaxRecept.Tests.Services;
public class RecipeServiceTests
{
    private readonly Mock<IRecipeRepository> _repositoryMock;
    private readonly RecipeService _service;

    public RecipeServiceTests()
    {
        _repositoryMock = new Mock<IRecipeRepository>();
        _service = new RecipeService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetRecipeByIdAsync_ShouldReturnRecipe_WhenRecipeExists()
    {
        //// Arrange
        //var recipeId = 1;
        //var recipe = new Recipe { Id = recipeId, Name = "Pancakes" };
        //_repositoryMock
        //    .Setup(repo => repo.GetRecipeByIdAsync(recipeId))
        //    .ReturnsAsync(recipe);

        //// Act
        //var result = await _service.GetRecipeByIdAsync(recipeId);

        //// Assert
        //result.Should().NotBeNull();
        //result.Id.Should().Be(recipeId);
        //result.Name.Should().Be("Pancakes");
        //_repositoryMock.Verify(repo => repo.GetRecipeByIdAsync(recipeId), Times.Once);
    }

    [Fact]
    public async Task UpdateRecipeAsync_ShouldCallRepositoryUpdate()
    {
        //// Arrange
        //var recipe = new Recipe { Id = 1, Name = "Updated Recipe" };

        //// Act
        //await _service.UpdateRecipeAsync(recipe);

        //// Assert
        //_repositoryMock.Verify(repo => repo.UpdateRecipeAsync(recipe), Times.Once);
    }

    [Fact]
    public async Task IngredientAutocomplete_ShouldReturnOptions_WhenTermIsProvided()
    {
    //    // Arrange
    //    var term = "Sugar";
    //    var options = new List<AutocompleteOption>
    //{
    //    new AutocompleteOption { Label = "Sugar", Value = "1" }
    //};
    //    _repositoryMock
    //        .Setup(repo => repo.IngredientAutocompleteAsync(term))
    //        .ReturnsAsync(options);

    //    // Act
    //    var result = await _service.IngredientAutocomplete(term);

    //    // Assert
    //    result.Should().NotBeNullOrEmpty();
    //    result.Should().HaveCount(1);
    //    result.Should().ContainSingle(o => o.Label == "Sugar");
    //    _repositoryMock.Verify(repo => repo.IngredientAutocompleteAsync(term), Times.Once);
    }
}