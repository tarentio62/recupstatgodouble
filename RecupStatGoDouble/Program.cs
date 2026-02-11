using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace RecupStatGoDouble
{
    class Program
    {
        public static int balance { get; set; }
        static void Main(string[] args)
        {
            int balance = 2600;
            int miseDepart = 1;
            int numeroTirage = 0;
            List<Tirage> tirages = new List<Tirage>();
            //if (File.Exists("tirages.xml"))
            //{

            //    System.Xml.Serialization.XmlSerializer reader =
            // new System.Xml.Serialization.XmlSerializer(typeof(List<Tirage>));
            //    System.IO.StreamReader file = new System.IO.StreamReader("tirages.xml");
            //    tirages = (List<Tirage>)reader.Deserialize(file);
            //    file.Close();
            //}
            //else
            //{



            bool bStop = false;
            WebClient foo = new WebClient();

            for (int i = 1570; i < 1580; i++)
            {
                if (bStop)
                    break;

             

             
                var url = "https://csgoempire.com/history?seed="+ i;

                foo.Headers.Add(HttpRequestHeader.Referer, "https://csgoempire.com/provably-fair?show_more=1");
                foo.Headers.Add(HttpRequestHeader.Cookie, "__cfduid=d77e58da077def90139da66a975c695361557659731; _ga=GA1.2.459677290.1557659735; _gid=GA1.2.720529292.1557659735; lang=en; intercom-id-okm1s2ii=09662d13-12cb-47b1-913d-c2ab1f660002; PHPSESSID=7hhfbgnu1pqrmq26j964j85901; _gat=1; _gat_gtag_UA_73550414_1=1; intercom-session-okm1s2ii=R3lDMHhWd3ZLQmxETldLcER5YzdVTFFsTDBNMUFDQmF4bkgrcjd5TTI0RTZrYzJHSmRWbFBXb2UzVm4vTVk1OC0tNGlvbm1VN1grM2JmczNZaHVkRkpLZz09--5f57ca6e8e4091537900df883e7b62230acb6919");
                foo.Headers.Add(HttpRequestHeader.UserAgent, "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/74.0.3729.131 Safari/537.36");
                var html = foo.DownloadString(url);

                var page = new HtmlAgilityPack.HtmlDocument();
                page.LoadHtml(html);
                Console.WriteLine("chargement du :" + url);
                if (page.DocumentNode.SelectNodes("//div[@class='icon-box']") == null || page.DocumentNode.SelectNodes("//div[@class='icon-box']").Count < 3)
                    break;

                List<HtmlNode> cells = page.DocumentNode.SelectNodes("//div[@class='icon-box']").ToList();

                var listLastTirage = new List<Tirage>();

                foreach (var cell in cells)
                {

                    int num = 0;

                    numeroTirage++;

                    Tirage tirage = new Tirage();
                    tirage.Round = numeroTirage;


                    tirage.Numero = num;
                    if (cell.InnerHtml.Contains("coin-bonus"))
                    {
                        tirage.Couleur = Couleurs.Vert;
                    }
                    else if (cell.InnerHtml.Contains("coin-ct"))
                    {
                        tirage.Couleur = Couleurs.Noir;
                    }
                    else if (cell.InnerHtml.Contains("coin-t"))
                    {
                        tirage.Couleur = Couleurs.Rouge;
                    }

                    tirages.Add(tirage);
                }

                Bet bet = null;
                var bPerdu = false;
                int nbrTour = 1;
                int index = 0;

                foreach (var tirage in tirages.OrderBy(x => x.Round))
                {
                    listLastTirage.Add(tirage);
                       index++;
                    if (index < 10)
                        continue;

                    //Verification du dernier BET
                    if (bet != null)
                    {
                        if (bet.Couleur == tirage.Couleur)
                        {
                            balance += (bet.Mise * 2);
                            bPerdu = false;
                            nbrTour = 1;
                        }
                        else
                        {
                            bPerdu = true;
                        }
                    }




                    //PROCHAIN BET
                    if (bet == null)
                    {
                        bet = new Bet();
                        bet.Couleur = getCouleurInverse(tirage.Couleur);
                        bet.Mise = 0;
                    }



                    //nouvelle mise

                    if (bPerdu)
                    {
                  
                        bet.Mise = bet.Mise * 2;
                     
                        nbrTour++;
                    }
                    else
                    {                       
                        bet.Mise = miseDepart;
                    }

        
                        bet.Couleur = getCouleurInverse(bet.Couleur);



                    if (bet != null)
                    {
                        balance -= bet.Mise;
                    }



                    if (balance < 0)
                    {
                        Console.WriteLine("BROOKKKK : " + balance + "NBR TOURS: " + nbrTour);
                        Console.WriteLine("Nombre de tour avant Ko: " + index);
                        bStop = true;
                        break;

                    }

                 
                }


                Console.WriteLine("Balance : " + balance);
              
            

            }



            //  }
            var pourcentRouge = (tirages.Where(x => x.Couleur == Couleurs.Rouge).Count() * 100) / tirages.Count;
            var pourcentNoir = (tirages.Where(x => x.Couleur == Couleurs.Noir).Count() * 100) / tirages.Count;
            var pourcentVert = (tirages.Where(x => x.Couleur == Couleurs.Vert).Count() * 100) / tirages.Count;


            
            Console.WriteLine("Rouge: " + pourcentRouge + "%");
            Console.WriteLine("Noir: " + pourcentNoir + "%");
            Console.WriteLine("Vert: " + pourcentVert + "%");
            Console.WriteLine("Nombre de tirages:" + tirages.Count);
            Console.WriteLine("Balance de depart: 750");
            Console.WriteLine("Balance final: " + balance);
            Console.ReadKey();
        }
        public static Couleurs getCouleurInverse(Couleurs couleur)
        {
            switch (couleur)
            {
                case Couleurs.Vert:
                    return Couleurs.Rouge;
                case Couleurs.Rouge:
                    return Couleurs.Noir;
                case Couleurs.Noir:
                    return Couleurs.Rouge;
                default:
                    return Couleurs.Rouge;
            }
        }


    }
}
