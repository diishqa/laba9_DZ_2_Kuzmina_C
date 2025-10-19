using HtmlAgilityPack;
using System;
using System.Threading.Tasks;
namespace laba9_DZ_2_Kuzmina_C
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string url = "https://example.com";
            if (!string.IsNullOrEmpty(url) )
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string html=await client.GetStringAsync(url);
                    HtmlDocument doc = new HtmlDocument();
                    doc.LoadHtml(html);
                    var titleNode = doc.DocumentNode.SelectSingleNode("//title");
                    if (titleNode != null)
                    {
                        Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
                    }
                    else
                    {
                        Console.WriteLine("Заголовок страницы не найден");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("URL не может быть пустым");
            }
          


            Console.ReadLine();
        }
    }
}
