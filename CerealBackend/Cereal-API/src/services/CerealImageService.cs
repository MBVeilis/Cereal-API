using Cereal_API.src.services.Interfaces;

namespace Cereal_API.src.services
{
    public class CerealImageService(IWebHostEnvironment environment) : ICerealImageService
    {
        public string? GetImagePath(string cerealImage)
        {
            if (!ManufacturerImages.TryGetValue(cerealImage, out var imageFile))
            {
                return null;
            }

            return Path.Combine(environment.WebRootPath!, "Cereal Pictures", imageFile);
        }

        private static readonly Dictionary<string, string> ManufacturerImages = new()
        {
            ["A"] = "Maypo.jpg",
            ["G"] = "Cheerios.jpg",
            ["K"] = "Frosted Flakes.png",
            ["N"] = "100%Bran.jpg",
            ["P"] = "Post Nat, Raisin Bran.jpg",
            ["Q"] = "Quaker Oatmeal.jpg",
            ["R"] = "Rice Chex.jpg"
        };

        private static readonly Dictionary<string, string> CerealImages = new()
        {
            ["100% Bran"] = "100%Bran.jpg",
            ["100% Natural Bran"] = "100%NaturalBran.jpg",
            ["All-Bran"] = "All-Bran.jpg",
            ["All-Bran with Extra Fiber"] = "All-Bran with Extra Fiber.jpg",
            ["Almond Delight"] = "Almond Delight.jpg",
            ["Apple Cinnamon Cheerios"] = "Apple Cinnamon Cheerios.png",
            ["Apple Jacks"] = "Apple Jacks.jpg",
            ["Basic 4"] = "Basic 4.jpg",
            ["Bran Chex"] = "Bran Chex.jpg",
            ["Bran Flakes"] = "Bran Flakes.jpg",
            ["Cap'n'Crunch"] = "Cap'n'Crunch.jpg",
            ["Cheerios"] = "Cheerios.jpg",
            ["Cinnamon Toast Crunch"] = "Cinnamon Toast Crunch.jpg",
            ["Clusters"] = "Clusters.jpg",
            ["Cocoa Puffs"] = "Cocoa Puffs.jpg",
            ["Corn Chex"] = "Corn Chex.jpg",
            ["Corn Flakes"] = "Corn Flakes.jpg",
            ["Corn Pops"] = "Corn Pops.jpg",
            ["Count Chocula"] = "Count Chocula.jpg",
            ["Cracklin' Oat Bran"] = "Cracklin' Oat Bran.jpg",
            ["Cream of Wheat (Quick)"] = "Cream of Wheat (Quick).png",
            ["Crispix"] = "Crispix.jpg",
            ["Crispy Wheat & Raisins"] = "Crispy Wheat & Raisins.jpg",
            ["Double Chex"] = "Double Chex.jpg",
            ["Froot Loops"] = "Froot Loops.jpg",
            ["Frosted Flakes"] = "Frosted Flakes.png",
            ["Frosted Mini-Wheats"] = "Frosted Mini-Wheats.jpg",
            ["Fruit & Fibre Dates, Walnuts, and Oats"] = "Fruit & Fibre Dates, Walnuts, and Oats.jpg",
            ["Fruitful Bran"] = "Fruitful Bran.jpg",
            ["Fruity Pebbles"] = "Fruity Pebbles.jpg",
            ["Golden Crisp"] = "Golden Crisp.jpg",
            ["Golden Grahams"] = "Golden Grahams.jpg",
            ["Grape Nuts Flakes"] = "Grape Nuts Flakes.jpg",
            ["Grape-Nuts"] = "Grape-Nuts.jpg",
            ["Great Grains Pecan"] = "Great Grains Pecan.jpg",
            ["Honey Graham Ohs"] = "Honey Graham Ohs.jpg",
            ["Honey Nut Cheerios"] = "Honey Nut Cheerios.jpg",
            ["Honey-comb"] = "Honey-comb.jpg",
            ["Just Right Crunchy Nuggets"] = "Just Right Crunchy Nuggets.jpg",
            ["Just Right Fruit & Nut"] = "Just Right Fruit & Nut.jpg",
            ["Kix"] = "Kix.jpg",
            ["Life"] = "Life.jpg",
            ["Lucky Charms"] = "Lucky Charms.jpg",
            ["Maypo"] = "Maypo.jpg",
            ["Muesli Raisins, Dates, & Almonds"] = "Muesli Raisins, Dates, & Almons.jpg",
            ["Muesli Raisins, Peaches, & Pecans"] = "Muesli Raisins, Peaches, & Pecans.jpg",
            ["Mueslix Crispy Blend"] = "Mueslix Crispy Blend.jpg",
            ["Multi-Grain Cheerios"] = "Multi-Grain Cheerios.jpg",
            ["Nut&Honey Crunch"] = "Nut&Honey Crunch.jpg",
            ["Nutri-Grain Almond-Raisin"] = "Nutri-Grain Almond-Raisin.jpg",
            ["Nutri-grain Wheat"] = "Nutri-Grain Wheat.jpg",
            ["Oatmeal Raisin Crisp"] = "Oatmeal Raisin Crisp.jpg",
            ["Post Nat. Raisin Bran"] = "Post Nat, Raisin Bran.jpg",
            ["Product 19"] = "Product 19.jpg",
            ["Puffed Rice"] = "Puffed Rice.jpg",
            ["Puffed Wheat"] = "Puffed Wheat.jpg",
            ["Quaker Oat Squares"] = "Quaker Oat Squares.jpg",
            ["Quaker Oatmeal"] = "Quaker Oatmeal.jpg",
            ["Raisin Bran"] = "Raisin Bran.jpg",
            ["Raisin Nut Bran"] = "Raisin Nut Bran.jpg",
            ["Raisin Squares"] = "Raisin Squares.jpg",
            ["Rice Chex"] = "Rice Chex.jpg",
            ["Rice Krispies"] = "Rice Krispies.jpg",
            ["Shredded Wheat"] = "Shredded Wheat.jpg",
            ["Shredded Wheat'n'Bran"] = "Shredded Wheat'n'Bran.jpg",
            ["Shredded Wheat spoon size"] = "Shredded Wheat spoon size.jpg",
            ["Smacks"] = "Smacks.jpg",
            ["Special K"] = "Special K.jpg",
            ["Strawberry Fruit Wheats"] = "Strawberry Fruit Wheats.jpg",
            ["Total Corn Flakes"] = "Total Corn Flakes.jpg",
            ["Total Raisin Bran"] = "Total Raisin Bran.jpg",
            ["Total Whole Grain"] = "Total Whole Grain.jpg",
            ["Triples"] = "Triples.jpg",
            ["Trix"] = "Trix.jpg",
            ["Wheat Chex"] = "Wheat Chex.jpg",
            ["Wheaties"] = "Wheaties.jpg",
            ["Wheaties Honey Gold"] = "Wheaties Honey Gold.jpg"
        };
    }
}
