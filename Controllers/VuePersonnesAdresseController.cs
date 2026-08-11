namespace GenesisDb.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models;
using Models.Dto;
using Services.Interface;
using GenesisDb.Utils;
using GenesisDb.Filters;
using GenesisDb.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text;
using System.IO;


public class VuePersonnesAdresseController  : Controller 
{
	private readonly IVuePersonnesAdresseService _service;
	

	public VuePersonnesAdresseController(IVuePersonnesAdresseService service)
	{
	   _service = service;
	   
	}

	// POST: /VuePersonnesAdresse/ExportToCsv
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> ExportToCsvAsync(VuePersonnesAdresseDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    // 3. On aplatit les données dans une liste de dictionnaires
	    var exportData = (results.Content ?? new List<VuePersonnesAdresse>()).Select(item => new Dictionary<string, object>
	    {
{ "IdPersonne", item.IdPersonne },
{ "Nom", item.Nom },
{ "Prenom", item.Prenom },
{ "IdAdresse", item.IdAdresse },
{ "Rue", item.Rue },
{ "Ville", item.Ville },
{ "CodePostal", item.CodePostal },
{ "Latitude", item.Latitude },
	    }).ToList();

	    var csvContent = await _service.ExportToCsvAsync(exportData);
	    var bytes = Encoding.UTF8.GetBytes(csvContent);

	    Response.Headers["Content-Disposition"] = "attachment; filename=VuePersonnesAdresse.csv";

	    return File(bytes, "text/csv; charset=utf-8");
	}

	// GET: /VuePersonnesAdresse

	// GET: /VuePersonnesAdresse
	public async Task<IActionResult> Index(int page = 0, int pageSize = 10, string? sortOrder = null, string? sortBy = null)
	{
	    string finalSortOrder = !string.IsNullOrEmpty(sortBy)
	        ? WebUtils.AddSort(sortOrder, sortBy)
	        : sortOrder;

	    var results = await _service.GetAllAsync(page, pageSize, finalSortOrder);


	    var vm = new VuePersonnesAdresseViewModel
	    {
	        VuePersonnesAdresses = results.Content ?? new List<VuePersonnesAdresse>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        CurrentSort = finalSortOrder
	    };

	    return View(vm);
	}

	// POST: /VuePersonnesAdresse/Search
	[HttpPost]
	public async Task<IActionResult> Search(VuePersonnesAdresseDto dto, int page = 0, int pageSize = 10, string? sortOrder = null)
	{
	    var results = await _service.SearchAsync(dto, page, pageSize, sortOrder);


	    var vm = new VuePersonnesAdresseViewModel
	    {
	        VuePersonnesAdresses = results.Content ?? new List<VuePersonnesAdresse>(),
	        Page = results.Page ?? new PageInfo { Number = page, Size = pageSize },
	        SearchVuePersonnesAdresseCriteria = dto,
	        CurrentSort = sortOrder ?? string.Empty
	    };

	    return View("Index", vm);
	}

	// GET: /VuePersonnesAdresse/Details/idPersonne
	public async Task<IActionResult> Details(int idPersonne)
	{
	    var vuePersonnesAdresse = await _service.GetByIdAsync(idPersonne);
	    if (vuePersonnesAdresse == null) return NotFound();


	    var vm = new VuePersonnesAdresseViewModel
	    {
	        VuePersonnesAdresse = vuePersonnesAdresse,
	    };

	    return View(vm);
	}







}
