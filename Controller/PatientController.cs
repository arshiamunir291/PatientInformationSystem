using Microsoft.AspNetCore.Mvc;
using PatientInformationSystem.Models;
using PatientInformationSystem.Services;
using Microsoft.AspNetCore.Authorization;

namespace PatientInformationSystem.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientController(IPatientService patientService) : ControllerBase
    {
        [HttpGet("all-patients")]
        [ProducesResponseType(typeof(List<PatientList>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await patientService.GetAllPatients();
            return Ok(patients);
        }

        [HttpGet("get-by-id/{id}")]
        [ProducesResponseType(typeof(PatientDetail), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await patientService.GetPatientById(id);

            if (patient == null)
                return NotFound(new { message = "Patient with this Id not found" });

            return Ok(patient);
        }

        [HttpPost("create")]
        [ProducesResponseType(typeof(PatientDetail), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(AddPatient model)
        {
            var createdPatient = await patientService.AddPatient(model);
            return CreatedAtAction(nameof(GetById), new { id = createdPatient.PatientId }, createdPatient);
        }

        [HttpPut("update/{id}")]
        [ProducesResponseType(typeof(PatientDetail), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody]UpdatePatient model)
        {
            var updatedPatient = await patientService.UpdatePatient(id, model);

            if (updatedPatient == null)
                return NotFound(new { message = "Patient with this Id not found" });

            return Ok(updatedPatient);
        }

        [HttpDelete("delete/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await patientService.DeletePatient(id);

            if (!isDeleted)
                return NotFound(new { message = "Patient with this Id not found" });

            return NoContent();
        }
    }
}