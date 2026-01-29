using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentoController : Controller
    {
        RepositoryDepartamentos repo;
        public DepartamentoController()
        {
            this.repo = new RepositoryDepartamentos();
        }
        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = await this.repo.GetAllDepartamentosAsync();
            return View(departamentos);
        }

        public IActionResult Create()
        {
            return View();
        }
        //En los métodos POST de los controladores SI que recibimos

        //los objetos 

        [HttpPost]

        public async Task<IActionResult> Create(Departamento dept)

        {

            await this.repo.InsertDepartamentoAsync(dept.DEPT_NO, dept.DNOMBRE, dept.LOC);



            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Details(int dept_no)
        {
            Departamento dept = await this.repo.FindDepartamentoByDept_NoAsync(dept_no);
            return View(dept);
        }
        public async Task<IActionResult> Edit(int dept_no)
        {
            Departamento dept = await this.repo.FindDepartamentoByDept_NoAsync(dept_no);
            return View(dept);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(Departamento dept)
        {
            await this.repo.UpdateDepartamentoAsync(dept.DEPT_NO, dept.DNOMBRE, dept.LOC);
            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Delete(int dept_no)
        {
            await this.repo.DeleteDepartamentoAsync(dept_no);
            return RedirectToAction("Index");
        }
    }
}

