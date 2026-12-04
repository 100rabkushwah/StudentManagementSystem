using CRUDAppUsingASPCoreWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using System.Text;
using Humanizer;

namespace CRUDAppUsingASPCoreWebAPI.Controllers
{
    public class StudentController : Controller
    {
        private string url = "https://studentmanagementsystemapi.runasp.net/api/StudentAPI/"; //this is our root url
        private HttpClient client = new HttpClient();
        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if (response.IsSuccessStatusCode) { 
                string result = response.Content.ReadAsStringAsync().Result; //string me convert kr dega json ko
                Console.WriteLine(result);
                List<Student> data = JsonConvert.DeserializeObject<List<Student>>(result); // it will convert to list of student and this can be null
                if (data != null)
                {
                    students = data;
                }
            }
            return View(students);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        //To jb aap insert ka form fill karoge to yeh wala action method call hoga
        [HttpPost]
        public IActionResult Create(Student std)// form ka data yeha catch ho jayega std parameter me
        {
            //yeh line form ke data ko json me serialize karegi
            //json me convert krke phir uss json ko string me assign kr lia
            string data = JsonConvert.SerializeObject(std);

            //formated json me convert kr degi means formatted text ke andar convert karega
            StringContent content = new StringContent(data, Encoding.UTF8,"application/json");

            Console.WriteLine(url);
            HttpResponseMessage response = client.PostAsync(url, content).Result;

            if (response.IsSuccessStatusCode) 
            {
                TempData["Insert_message"] = "Student Added...";//issko aap Index.cshtml ke andar call karoge
                return RedirectToAction("Index"); // after insertion it will redirect to Index view where we are showing all the data
            }
            return View();
        }


        //yeh me Update karunga student
        // to jb aap Edit pr click karoge to aapko http://studentmanagementsystemapi.runasp.net/api/Student/Edit/16 yeh URL milegi
        // it means ki yeh Edit ke action method ke pass gya hai aur sath me Id le kr gya hai
        //so It means I have to create an action method jisska naam me edit rakhunga jo ki parameter lega of type integer jiske andar me id store karunga
        //aur store krne ke aad me iss id ke upr job particular student hai uska record me update wale form me display karwayunga

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student std = new Student();
            //ab me yeha pr yeh wali /api/StudentAPI/{id} http://studentmanagementsystemapi.runasp.net/api/StudentAPI/2 api hit karunga
            // aur isske through jo particular student hai uska record me update ke form me update karayunga
            HttpResponseMessage response = client.GetAsync(url+id).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result; //string me convert kr dega json ko
                var data = JsonConvert.DeserializeObject<Student>(result); // it will convert to list of student and this can be null
                if (data != null)
                {
                    std = data;
                }

            }
            return View(std);
        }
        [HttpPost]
        public IActionResult Edit(Student std)// form ka data yeha catch ho jayega std parameter me
        {
            //yeh line form ke data ko json me serialize karegi
            //json me convert krke phir uss json ko string me assign kr lia
            string data = JsonConvert.SerializeObject(std);

            //formated json me convert kr degi means formatted text ke andar convert karega
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");

            Console.WriteLine(url);
            HttpResponseMessage response = client.PutAsync(url+std.id, content).Result;
            Console.Write("URL = "+url+std.id);

            if (response.IsSuccessStatusCode)
            {
                TempData["Update_message"] = "Student Updated...";//issko aap Index.cshtml ke andar call karoge
                return RedirectToAction("Index"); // after insertion it will redirect to Index view where we are showing all the data
            }
            return View();
        }

        //yeh se details dekhne ke lia
        [HttpGet]
        public IActionResult Details(int id)
        {
            List<Student> students = new List<Student>();

            // Fetch all students in ONE API call
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;

                students = JsonConvert.DeserializeObject<List<Student>>(result)
                           ?? new List<Student>();
            }

            // Find currently selected student
            Student std = students.FirstOrDefault(s => s.id == id);

            if (std == null)
            {
                return NotFound();
            }

            // Send complete list to Details View
            ViewBag.StudentsJson =
                System.Text.Json.JsonSerializer.Serialize(students);

            return View(std);
        }


        //Deleting User
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Student std = new Student();
            //ab me yeha pr yeh wali /api/StudentAPI/{id} http://studentmanagementsystemapi.runasp.net/api/StudentAPI/2 api hit karunga
            // aur isske through jo particular student hai uska record me update ke form me update karayunga
            HttpResponseMessage response = client.GetAsync(url + id).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result; //string me convert kr dega json ko
                var data = JsonConvert.DeserializeObject<Student>(result); // it will convert to list of student and this can be null
                if (data != null)
                {
                    std = data;
                }

            }
            return View(std);//yeh delete ka view show karayega
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            Student std = new Student();
            //ab me yeha pr yeh wali /api/StudentAPI/{id} http://studentmanagementsystemapi.runasp.net/api/StudentAPI/2 api hit karunga
            // aur isske through jo particular student hai uska record me update ke form me update karayunga
            HttpResponseMessage response = client.DeleteAsync(url + id).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["Delete_message"] = "Student Deleted...";//issko aap Index.cshtml ke andar call karoge
                return RedirectToAction("Index");

            }
            return View();//yeh delete ka view show karayega
        }

    }
}
