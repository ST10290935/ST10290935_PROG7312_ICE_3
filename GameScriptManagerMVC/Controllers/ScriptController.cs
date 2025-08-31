using Microsoft.AspNetCore.Mvc;

using GameScriptManagerMVC.Models;

namespace GameScriptManagerMVC.Controllers
{
    public class ScriptController : Controller
    {
        private static ScriptLinkedList scriptList = new ScriptLinkedList();
        private static List<string> sortedStories = new();
        private static int currentIndex = 0;

        static ScriptController()
        {
            // Populate unordered script
            scriptList.AddNode(3, "With every line of code mastered, Alex gains experience points, leveling up and unlocking new abilities like Debugging Dash and Algorithmic Aura.");
            scriptList.AddNode(12, "The tale of Alex, the IT student-turned-digital-legend, is forever etched in the annals of Cybersphere, inspiring aspiring programmers to pursue their dreams.");
            scriptList.AddNode(4, "The Firewall Fortress looms ahead, its defenses formidable, but Alex's mastery of cybersecurity allows them to breach the walls with a series of perfectly timed hacks.");
            scriptList.AddNode(2, "Armed with a trusty keyboard and a digital sword, Alex enters the Coding Caverns, where bugs and glitches guard the treasures of programming wisdom.");
            scriptList.AddNode(1, "In the virtual realm of Cybersphere, our hero, Alex, a determined IT student, embarks on an epic quest for knowledge.");
            scriptList.AddNode(7, "Along the journey, Alex forges alliances with NPC coders, forming a guild known as 'Syntax Sentinels,' united by their dedication to digital mastery.");
            scriptList.AddNode(10, "Victory is hard-won, but Alex's leadership and IT prowess lead to the defeat of the Malware Marauders, restoring peace to Cybersphere.");
            scriptList.AddNode(11, "Celebrated as a digital hero, Alex stands at the forefront of innovation, using the knowledge gained to create groundbreaking applications that shape the future of technology.");
            scriptList.AddNode(9, "In a climactic battle, Alex and the Syntax Sentinels engage in a virtual war, using complex algorithms and strategic thinking to outwit the Malware Marauders' schemes.");
            scriptList.AddNode(5, "Inside the fortress, a virtual reality riddle awaits – a puzzle that can only be solved by applying principles of encryption and decryption learned during countless late-night study sessions.");
            scriptList.AddNode(6, "Emerging victorious, Alex discovers the hidden Repository of the Ancients, a collection of long-lost IT texts rumored to contain the ultimate programming language.");
            scriptList.AddNode(8, "The guild faces its nemesis in the form of the Malware Marauders, a rival group aiming to spread chaos and disrupt the digital realm.");

            // Sort stories once
            scriptList.Sort();
            sortedStories = scriptList.GetAllStories();
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult FullView()
        {
            return View(sortedStories);
        }

        public IActionResult LineView()
        {
            ViewBag.CurrentStory = sortedStories[currentIndex];
            return View();
        }

        [HttpPost]
        public IActionResult Next()
        {
            if (currentIndex < sortedStories.Count - 1)
                currentIndex++;
            return RedirectToAction("LineView");
        }

        [HttpPost]
        public IActionResult Previous()
        {
            if (currentIndex > 0)
                currentIndex--;
            return RedirectToAction("LineView");
        }
    }
}
