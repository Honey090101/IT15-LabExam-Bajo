using IT15_LabExam_Bajo.Data;
using IT15_LabExam_Bajo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_LabExam_Bajo.Controllers
{
    public class PayrollController : Controller
    {
        private readonly AppDbContext _context;

        public PayrollController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Payroll
        public async Task<IActionResult> Index()
        {
            var payrolls = await _context.Payrolls
                .Include(p => p.Employee)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
            return View(payrolls);
        }

        // GET: Payroll/ByEmployee/5
        public async Task<IActionResult> ByEmployee(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            var payrolls = await _context.Payrolls
                .Include(p => p.Employee)
                .Where(p => p.EmployeeId == id)
                .OrderByDescending(p => p.Date)
                .ToListAsync();

            ViewBag.Employee = employee;
            return View(payrolls);
        }

        // GET: Payroll/Create
        public IActionResult Create(int? employeeId)
        {
            ViewBag.Employees = new SelectList(_context.Employees.OrderBy(e => e.LastName), "EmployeeId", "FullName", employeeId);
            var payroll = new Payroll
            {
                EmployeeId = employeeId ?? 0,
                Date = DateTime.Today
            };
            return View(payroll);
        }

        // POST: Payroll/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,Date,DaysWorked,Deduction")] Payroll payroll)
        {
            if (ModelState.IsValid)
            {
                // Business Logic: Auto-compute GrossPay and NetPay
                var employee = await _context.Employees.FindAsync(payroll.EmployeeId);
                if (employee == null)
                {
                    ModelState.AddModelError("EmployeeId", "Selected employee not found.");
                }
                else
                {
                    payroll.GrossPay = payroll.DaysWorked * employee.DailyRate;
                    payroll.NetPay = payroll.GrossPay - payroll.Deduction;

                    if (payroll.NetPay < 0)
                    {
                        ModelState.AddModelError("Deduction", "Deduction cannot exceed Gross Pay.");
                    }
                    else
                    {
                        _context.Add(payroll);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Payroll record added successfully!";
                        return RedirectToAction(nameof(ByEmployee), new { id = payroll.EmployeeId });
                    }
                }
            }

            ViewBag.Employees = new SelectList(_context.Employees.OrderBy(e => e.LastName), "EmployeeId", "FullName", payroll.EmployeeId);
            return View(payroll);
        }

        // GET: Payroll/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var payroll = await _context.Payrolls
                .Include(p => p.Employee)
                .FirstOrDefaultAsync(p => p.PayrollId == id);

            if (payroll == null) return NotFound();

            ViewBag.Employees = new SelectList(_context.Employees.OrderBy(e => e.LastName), "EmployeeId", "FullName", payroll.EmployeeId);
            return View(payroll);
        }

        // POST: Payroll/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PayrollId,EmployeeId,Date,DaysWorked,Deduction")] Payroll payroll)
        {
            if (id != payroll.PayrollId) return NotFound();

            if (ModelState.IsValid)
            {
                var employee = await _context.Employees.FindAsync(payroll.EmployeeId);
                if (employee == null)
                {
                    ModelState.AddModelError("EmployeeId", "Selected employee not found.");
                }
                else
                {
                    payroll.GrossPay = payroll.DaysWorked * employee.DailyRate;
                    payroll.NetPay = payroll.GrossPay - payroll.Deduction;

                    if (payroll.NetPay < 0)
                    {
                        ModelState.AddModelError("Deduction", "Deduction cannot exceed Gross Pay.");
                    }
                    else
                    {
                        try
                        {
                            _context.Update(payroll);
                            await _context.SaveChangesAsync();
                            TempData["Success"] = "Payroll record updated successfully!";
                        }
                        catch (DbUpdateConcurrencyException)
                        {
                            if (!_context.Payrolls.Any(p => p.PayrollId == payroll.PayrollId))
                                return NotFound();
                            else throw;
                        }
                        return RedirectToAction(nameof(ByEmployee), new { id = payroll.EmployeeId });
                    }
                }
            }

            ViewBag.Employees = new SelectList(_context.Employees.OrderBy(e => e.LastName), "EmployeeId", "FullName", payroll.EmployeeId);
            return View(payroll);
        }

        // GET: Payroll/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var payroll = await _context.Payrolls
                .Include(p => p.Employee)
                .FirstOrDefaultAsync(p => p.PayrollId == id);

            if (payroll == null) return NotFound();

            return View(payroll);
        }

        // POST: Payroll/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            int empId = 0;
            if (payroll != null)
            {
                empId = payroll.EmployeeId;
                _context.Payrolls.Remove(payroll);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Payroll record deleted successfully!";
            }
            return RedirectToAction(nameof(ByEmployee), new { id = empId });
        }
    }
}
