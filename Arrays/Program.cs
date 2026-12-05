string[] firstNames = new string[5];
firstNames[0] = "Arman";
firstNames[1] = "Eva";
firstNames[2] = "Anjelica";
firstNames[3] = "Monroe";
firstNames[4] = "Naomi";

firstNames[0] = "Stacey";

string data = "Alexis Crystal, Alice Zaffyre, Anjlica, Anna Swix, Cayla, Clover, Elin Holm," +
              "Eliz Benson, Elizabeth T., Emily Cutie, Era Queen, Eva Elfie," +
              "Eva Generosi, Evelin Elle, Freya Mayer, Gina Gerson, Guerlain," +
              "Jenny Wild, Jessey, Julia Brown, Kama Oxi, Kelly Collins, Kira Kyox," +
              "Kitty Wild, Leah Maus, Lena Reif, Lika Star, Marina Visconti, Melena Maria," +
              "Mila Azul, Nancy A, Nekane, Nikki Hill, Nikoletta Queen, Paula Shy, Polly Yangs," +
              "Rebecca Volpetti, Sasha Sparrow, Sia Siberia, Sonya Blaze, Stacy Cruz," +
              "Sybil, Vixi Rafi";
string[] fullNames = data.Split(", ");

foreach (string name in fullNames)
{
    Console.WriteLine(name);
}