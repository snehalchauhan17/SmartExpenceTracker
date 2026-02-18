using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartExpenseTracker.Application.Interfaces;
using SmartExpenseTracker.Domain.Entities;

namespace SmartExpenseTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseRepository _expenseRepository;
        public ExpensesController(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var expenses = await _expenseRepository.GetAllAsync();
            return Ok(expenses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var expense = await _expenseRepository.GetByIdAsync(id);
            if (expense == null)
                return NotFound();

            return Ok(expense);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Expense expense)
        {
            await _expenseRepository.AddAsync(expense);
            return Ok(expense);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Expense expense)
        {
            await _expenseRepository.UpdateAsync(expense);
            return Ok(expense);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _expenseRepository.DeleteAsync(id);
            return Ok();
        }
    }

}
