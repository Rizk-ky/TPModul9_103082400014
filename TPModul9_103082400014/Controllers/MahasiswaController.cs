using Microsoft.AspNetCore.Mvc;
using TPModul9_103082400014.Model;

namespace tpmodul9_NIM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MahasiswaController : ControllerBase
    {
        private static List<Mahasiswa> mahasiswas = new List<Mahasiswa>
        {
            new Mahasiswa { Id = 1, Nama = "rizky", Nim = "103082400014" },
            new Mahasiswa { Id = 2, Nama = "Fadhil", Nim = "103082400012" },
            new Mahasiswa { Id = 3, Nama = "Rakha", Nim = "1030824000010" }
        };

        private static int nextId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Mahasiswa>> GetAllMahasiswa()
        {
            return Ok(mahasiswas);
        }

        [HttpGet("{id}")]
        public ActionResult<Mahasiswa> GetMahasiswa(int id)
        {
            var mahasiswa = mahasiswas.FirstOrDefault(m => m.Id == id);

            if (mahasiswa == null)
            {
                return NoContent();
            }

            return Ok(mahasiswa);
        }

        [HttpPost]
        public ActionResult<IEnumerable<Mahasiswa>> PostMahasiswa(Mahasiswa mahasiswa)
        {
            if (string.IsNullOrEmpty(mahasiswa.Nama) || string.IsNullOrEmpty(mahasiswa.Nim))
            {
                return BadRequest("Nama dan NIM tidak boleh kosong");
            }

            mahasiswa.Id = nextId++;
            mahasiswas.Add(mahasiswa);

            return CreatedAtAction(nameof(GetMahasiswa), new { id = mahasiswa.Id }, mahasiswa);
        }

        [HttpDelete("{id}")]
        public ActionResult<IEnumerable<Mahasiswa>> DeleteMahasiswa(int id)
        {
            var mahasiswa = mahasiswas.FirstOrDefault(m => m.Id == id);

            if (mahasiswa == null)
            {
                return NotFound();
            }

            mahasiswas.Remove(mahasiswa);

            return NoContent();
        }
    }
}