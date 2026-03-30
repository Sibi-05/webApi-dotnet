using System;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controller;

public static class PersonController
{
    public static void MapPersons(this WebApplication app)
    {
    var group=app.MapGroup("/api/people");

    group.MapGet("/",GetPeople);
    group.MapGet("/{id:int}",GetPerson);
    group.MapPost("/",CreatePerson);
    group.MapPut("/{id:int}",UpdatePerson);
    group.MapDelete("/{id:int}",DeletePerson);
    }

    private static async Task<IResult> GetPerson(int id,AppDbContext context)
    {
       
            try
                {
                        var person=await context.People.FindAsync(id);

                        if(person is null)
                        {
                                return TypedResults.NotFound();
                        }
                        return TypedResults.Ok(person);
                }
                catch(Exception ex)
                {
                        return TypedResults.InternalServerError(ex.Message);
                }
    }
    private static async Task<IResult> CreatePerson(Person person, AppDbContext context)
    {
                try
                {
                        context.People.Add(person);
                        await context.SaveChangesAsync();
                        return TypedResults.Created($"/api/people/{person.Id}",person);
                }
                catch(Exception ex)
                {
                        return TypedResults.InternalServerError(ex.Message);
                }
    }

    private static async Task<IResult> GetPeople(AppDbContext context)
    {
                try
                {
                        var people=await context.People.ToListAsync();
                        return TypedResults.Ok(people);
                }
                catch(Exception ex)
                {
                        return TypedResults.InternalServerError(ex.Message);
                }
    }

    private static async Task<IResult> UpdatePerson(int id,Person person,AppDbContext context)
    {
       
            try
                {
                        var user = await context.People.FindAsync(id);

                        if (user == null || id != person.Id)
                        {
                        return TypedResults.NotFound();
                        }

                        user.FirstName = person.FirstName;
                        user.LastName = person.LastName;

                        await context.SaveChangesAsync();

                        return TypedResults.NoContent();
                }
                catch(Exception ex)
                {
                        return TypedResults.InternalServerError(ex.Message);
                }
    }

    private static async Task<IResult> DeletePerson(int id,AppDbContext context)
    {
       
            try
                {
                        var user = await context.People.FindAsync(id);

                        if (user == null)
                                return TypedResults.NotFound();

                        context.People.Remove(user);
                        await context.SaveChangesAsync();

                        return TypedResults.NoContent();
                }
                catch(Exception ex)
                {
                        return TypedResults.InternalServerError(ex.Message);
                }
    }
}
