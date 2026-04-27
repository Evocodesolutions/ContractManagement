using Planning.Areas.Admin.Models.ContractManagementViewModel;
using Planning.Areas.Admin.Providers.ContractManagementProvider;
using Planning.Planning.Entities;
using System.IO;
using System.Web.Mvc;

namespace Planning.Areas.Admin.Controllers.ContractManagementController
{
    public class DocumentController : Controller
    {
        // GET: Admin/Document
        PLANNINGEntities ent = new PLANNINGEntities();
        DocumentProvider doc = new DocumentProvider();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult DocumentTypeIndex()
        {
            var result = doc.GetAllDocumentTypes();
            return View(result);
        }
        public ActionResult InsertDocumentType(int? id)
        {
            return View(doc.GetDocumentTypeById(id) ?? new DocumentTypeViewModel());
        }
        [HttpPost]
        public ActionResult InsertDocumentType(DocumentTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                int result = doc.InsertUpdateDocumentType(model);
                if (result == 1)
                {
                    return RedirectToAction("DocumentTypeIndex");
                }
                else
                {
                    TempData["alreadyexist"] = (result == 2) ? "Name Already Present" : "Please Fill All mandatory field";
                }
            }
            return View(model);
        }
        public ActionResult DeleteDocumentType(int id)
        {
            TempData["msg"] = (doc.IsDeletedDocumentType(id)) ? "Delete SuccessFully" : "Error";
            return RedirectToAction("DocumentTypeIndex");
        }
        public ActionResult UploadDocument(int id)
        {
            DocumentViewModel model = new DocumentViewModel();
            model.ProjectGendetailId = id;
            model.List = doc.GetAllDocumentBySamjhautaId(id);
            return View(model ?? new DocumentViewModel());
        }
        public ActionResult AddMoreDocument()
        {
            DocumentViewModel model = new DocumentViewModel();
            return PartialView("_AddMoreDocument", model);
        }

        [HttpPost]
        public ActionResult AddMoreDocument(DocumentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Msg"] = "";
                return View(model);
            }
            else
            {
                var imagePath = "/ContractDocuments/";

                var deleteExistingDocs = doc.RemoveDocuments(model.ProjectGendetailId ?? 0);
                if (model.List.Count > 0)
                {
                    foreach (var item in model.List)
                    {
                        if (item.File != null || item.ImagePath != null)
                        {

                            if (item.Id <= 0)
                            {
                                var fileName = Path.GetFileName(item.File.FileName);
                                var path = Path.Combine(Server.MapPath(imagePath), fileName);
                                item.File.SaveAs(path);
                                item.ImagePath = imagePath + item.File.FileName;
                            }
                           
                            item.ProjectGendetailId = model.ProjectGendetailId;
                            var result = doc.UploadPlanningDocuments(item);
                        }
                    }
                }
            }
            return RedirectToAction("UploadDocument", new { id = model.Id });
          
        }
        public ActionResult Gallery(int id)
        {
            DocumentViewModel model = new DocumentViewModel();
            model = doc.GetDocsId(id);
            return View(model);
        }
    }
}