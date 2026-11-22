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
    public class MoviesController : ControllerBase
    {
        private readonly IDbConnection _db;

        public MoviesController(IDbConnection db)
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

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetMovieById(int id) {
            var sql = @"
                SELECT m.*, g.*, r.*, u.*
                FROM Movie m
                INNER JOIN Genre g
                ON m.GenreId = g.Id
                LEFT OUTER JOIN Review r
                ON m.Id = r.MovieId
                LEFT OUTER JOIN UserSnapshot u
                ON u.UserId = r.CreatedBy
                WHERE m.Id = @Id
                AND(r.IsPublished = 1 OR r.Id IS NULL)";


            Movie? movie = null;

            await _db.QueryAsync<Movie, Genre, Review, User, Movie>(
                sql,
                (m, g, r, u) =>
                {
                    if (movie == null)
                    {
                        movie = m;
                        movie.Genre = g;
                        movie.Reviews = new List<Review>();
                    }

                    if (r != null)
                    {
                        r.User = u;
                        movie.Reviews.Add(r);
                    }

                    return movie;
                },
                new { Id = id },
                splitOn: "Id,Id,UserId"
            );

            return Ok(movie);
        }

    }
}
