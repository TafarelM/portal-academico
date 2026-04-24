using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PortalAcademico.Data;
using System.Security.Claims;

namespace PortalAcademico.Controllers;

public class MatriculasController : Controller
{
    private readonly ApplicationDbContext _context;

    public MatriculasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // LISTA
    public async Task<IActionResult> Index()
    {
        var lista = await _context.Matriculas
            .Include(m => m.Curso)
            .ToListAsync();

        return View(lista);
    }

    // GET CREATE
    public IActionResult Create()
    {
    CargarCursos();
    return View();
    }

    // POST CREATE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Matricula m)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            ModelState.AddModelError("", "Usuario no autenticado");
        }

        m.UsuarioId = userId;
        m.Estado = "Pendiente";
        m.FechaRegistro = DateTime.Now;

        ModelState.Remove("UsuarioId");
        ModelState.Remove("Estado");
        ModelState.Remove("FechaRegistro");
        ModelState.Remove("Curso");

        if (!ModelState.IsValid)
        {
            CargarCursos();
            return View(m);
        }

        var curso = await _context.Cursos.FindAsync(m.CursoId);

        if (curso == null)
        {
            ModelState.AddModelError("", "Curso no encontrado");
            CargarCursos();
            return View(m);
        }

        // 🔒 VALIDAR DUPLICADO
        var existe = await _context.Matriculas
            .AnyAsync(x => x.CursoId == m.CursoId && x.UsuarioId == userId);

        if (existe)
        {
            ModelState.AddModelError("", "Ya estás matriculado en este curso");
            CargarCursos();
            return View(m);
        }

        // 🔥 🔥 🔥 AQUI ESTABA TU ERROR 🔥 🔥 🔥
        var cantidad = await _context.Matriculas
            .Where(x => x.CursoId == m.CursoId && x.Estado != "Cancelada")
            .CountAsync();

        if (cantidad >= curso.CupoMaximo)
        {
            ModelState.AddModelError("", "Cupo lleno");
            CargarCursos();
            return View(m);
        }

        _context.Add(m);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private void CargarCursos()
    {
        ViewBag.Cursos = new SelectList(
            _context.Cursos.Where(c => c.Activo).ToList(),
            "Id",
            "Nombre"
        );
    }
}