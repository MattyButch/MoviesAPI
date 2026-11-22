using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MoviesAPI.DTOs;
using System.Data;
using Dapper;

namespace MoviesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly IDbConnection _db;

        public ValuesController(IDbConnection db)
        {
            
            {
                _db = db;
            }

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAll()
        {
            var sql = @"
                SELECT m.*, g.*
                FROM Movie m
                INNER JOIN Genre g
                ON m.GenreId = g.Id";


            var movies = await _db.QueryAsync<Movie, Genre, Movie>(
                  sql,
                  (movie, genre) =>
                  {
                      movie.Genre = genre;
                      return movie;
                  },
                  splitOn: "Id"
              );

            return Ok(movies);
        }
    }
}
