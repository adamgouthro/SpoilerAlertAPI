using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SpoilerAlertAPI.DTOs;
using SpoilerAlertAPI.Models;
using System.Data;

namespace SpoilerAlertAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DirectorController : ControllerBase
    {
        private readonly IDbConnection _db;

        // Constructor
        public DirectorController(IDbConnection db)
        {
            // Initialize
            _db = db;

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpoilerAlert>>> GetAllDirectors()
        {

            var sql = "SELECT * FROM Director";

            var directors = await _db.QueryAsync<Director>(sql);

            return Ok(directors);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IEnumerable<SpoilerAlert>>> GetDirectorById(int id)
        {
            var sql = "SELECT d.*, m.* " +
                "FROM Director d " +
                "LEFT OUTER JOIN Movie m ON m.DirectorId = d.Id " +
                "WHERE d.Id = @Id";

            Director? director = null;

            await _db.QueryAsync<Director, SpoilerAlert, Director>(sql,
                (d, m) =>
                {
                    if (director == null)
                    {
                        director = d;
                        director.Movies = new List<SpoilerAlert>();
                    }

                    if (m != null)
                    {
                        director.Movies.Add(m);
                    }
                    return director;
                },
                new { Id = id },
                splitOn: "Id");

            return Ok(director);
        }
    }
}

