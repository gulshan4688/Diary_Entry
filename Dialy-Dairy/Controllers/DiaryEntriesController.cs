using Dialy_Dairy.Data;
using Dialy_Dairy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dialy_Dairy.Controllers {
    public class DiaryEntriesController : Controller {
        private readonly ApplicationDbContext _db;

        public DiaryEntriesController(ApplicationDbContext db) {
            _db = db;
        }
        public IActionResult Index() {
            List<DiaryEntry> objDiaryEntryList = _db.DiaryEntries.ToList();
            // well go to index.csHtml and check what we need , we need List<DiaryEntries> here it is coming from the data base so we created a list here of type DiaryEntries and we will pass into views() so that the index.csHtml which will be responsible for showing the table can refer this List<DiaryEntries> objDiaryEntryList.
            return View(objDiaryEntryList);
        }
        public IActionResult Create() {

            return View();
        }
        [HttpPost]
        public IActionResult Create(DiaryEntry obj) {
            // our database has a table DairyEntries and we will add a obj which is coming from the view after hitting the btn create
            // this is client side validation 
            if (obj != null && obj.Title.Length < 3) {
                ModelState.AddModelError("Title", "Title too short");
            }
            if (ModelState.IsValid) {

                _db.DiaryEntries.Add(obj); // the entries are added to the table 
                _db.SaveChanges(); // here the data is actually saved int the table
                return RedirectToAction("Index");
                // here above you are not returning any view() u are just redirecting the page to some action that is index and redirecting only in the current controller and return to the index
            }
            return View(obj);


        }
        // actions for edit button 
        [HttpGet]
        public IActionResult Edit(int? id) {
            if (id == null || id == 0) {
                return NotFound();
            }
            DiaryEntry? diaryEntry = _db.DiaryEntries.Find(id);

            if (diaryEntry == null) {
                return NotFound();
            }

            return View(diaryEntry);
        }
        [HttpPost]
        public IActionResult Edit(DiaryEntry obj) {
            // our database has a table DairyEntries and we will add a obj which is coming from the view after hitting the btn create
            // this is client side validation 
            if (obj != null && obj.Title.Length < 3) {
                ModelState.AddModelError("Title", "Title too short");
            }
            if (ModelState.IsValid) {

                _db.DiaryEntries.Update(obj); // the entries are updated in the table 
                _db.SaveChanges(); // here the data is actually saved int the table
                return RedirectToAction("Index");
                // here above you are not returning any view() u are just redirecting the page to some action that is index and redirecting only in the current controller and return to the index
            }
            return View(obj);
        }
        [HttpGet]
        public IActionResult Delete(int? id) {
            if (id == null || id == 0) {
                return NotFound();
            }
            DiaryEntry? diaryEntry = _db.DiaryEntries.Find(id);

            if (diaryEntry == null) {
                return NotFound();
            }

            return View(diaryEntry);
        }
        [HttpPost]
        public IActionResult Delete(DiaryEntry obj) {
            _db.DiaryEntries.Remove(obj); // the entries are Removed from the table 
            _db.SaveChanges(); // here the data is actually saved int the table
            return RedirectToAction("Index");
            // here above you are not returning any view() u are just redirecting the page to some action that is index and redirecting only in the current controller and return to the index

            return RedirectToAction("Index");
        }
    }
}
