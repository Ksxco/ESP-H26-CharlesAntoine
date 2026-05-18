using ESP.Application.DTOS;
using ESP.Application.Entities;
using ESP.Application.Interfaces;
using ESP.Application.UseCases;
using ESP.Domain.Interfaces.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Moq;
using NUnit.Framework;

namespace ESP.Tests;
public class UserServiceTests
{
    [Test]
    public async Task Register_ShouldCreateUser_WhenDataIsValid()
    {
        
    }

    [Test]
    public async Task Register_ShouldThrowConflictException_WhenEmailAlreadyExists()
    {
        
    }

    [Test]
    public async Task Register_ShouldHashPassword_WhenUserIsCreated()
    {
        
    }
}
