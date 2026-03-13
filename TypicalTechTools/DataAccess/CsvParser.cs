using TypicalTechTools.Models;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace TypicalTechTools.DataAccess
{
    public class CsvParser
    {
        private IWebHostEnvironment _hostingEnvironment;
        public CsvParser(IWebHostEnvironment environment)
        {
            _hostingEnvironment = environment;
        }

        #region Products

        public List<Product> ParseProducts()
        {
            string wwwRootPath = _hostingEnvironment.WebRootPath;

            string[] productLines = File.ReadAllLines(wwwRootPath + "\\data\\Products.csv");

            List<Product> productList = new List<Product>();

            foreach (var product in productLines)
            {
                string[] productSections = product.Split(',');

                if (productSections.Length >= 4)
                {
                    Product parsedProduct = new Product
                    {
                        ProductCode = int.Parse(productSections[0]),
                        ProductName = productSections[1],
                        ProductPrice = double.Parse(productSections[2]),
                        ProductDescription = productSections[3],
                    };
                    productList.Add(parsedProduct);
                }
                else
                {
                    return null;
                }
            }
            return productList;
        }

        public List<Product> GetProductsList(int productCode)
        {
            if (productCode == 0)
            {
                return null;
            }
            var allProducts = ParseProducts();
            return allProducts.Where(p => p.ProductCode == productCode).ToList();
        }

        public void Create(Product product, string sessionID)
        {
            string wwwRoothPath = _hostingEnvironment.WebRootPath;
            var existingProducts = ParseProducts();
            int newID = 1;
            if (existingProducts.Count != 0)
            {
                newID = existingProducts.OrderByDescending(p => p.ProductCode).FirstOrDefault().ProductCode + 1;
            }
            string productLine = $"{newID},{product.ProductName},{product.ProductPrice},{product.ProductDescription}";
            File.AppendAllLines(wwwRoothPath + "\\data\\Products.csv", new string[] { productLine });
        }

        public bool UpdateItem(Product updatedProduct)
        {
            string wwwRootPath = _hostingEnvironment.WebRootPath;
            var existingProducts = ParseProducts();
            bool productExists = false;

            Product existingProduct = existingProducts.FirstOrDefault(p => p.ProductCode == updatedProduct.ProductCode);

            if (existingProduct != null)
            {
                productExists = true;
                int productIndex = existingProducts.IndexOf(existingProduct);
                existingProducts[productIndex] = updatedProduct;

                string[] products = existingProducts.Select(p => p.ToCSVString()).ToArray();
                File.WriteAllLines(Path.Combine(wwwRootPath, "data", "Products.csv"), products);
            }
            return productExists;
        }

        public Product GetSingleProduct(int productCode)
        {
            var products = ParseProducts();

            return products.Where(c => c.ProductCode == productCode).FirstOrDefault();
        }

        public bool RemoveItem(int productCode)
        {
            string wwwRootPath = _hostingEnvironment.WebRootPath;
            var existingProducts = ParseProducts();
            bool exist = false;

            foreach (var product in existingProducts)
            {
                if (product.ProductCode == productCode)
                {
                    exist = true;
                }
            }
            if (exist)
            {
                Product oldProduct = existingProducts.Where(p => p.ProductCode == productCode).FirstOrDefault();
                existingProducts.Remove(oldProduct);
                string[] products = existingProducts.Select(p => p.ToCSVString()).ToArray();
                File.WriteAllLines(wwwRootPath + "\\data\\Products.csv", products);
            }
            return false;
        }
        #endregion

        #region Comments

        public List<Comment> ParseComments()
        {
            string wwwRootPath = _hostingEnvironment.WebRootPath;

            string[] commentLines = File.ReadAllLines(wwwRootPath + "\\data\\Comments.csv");

            List<Comment> commentList = new List<Comment>();

            foreach (var comment in commentLines)
            {
                string[] commentSections = comment.Split(',');

                Comment parsedComment = new Comment
                {
                    CommentId = int.Parse(commentSections[0]),
                    CommentText = commentSections[1],
                    // ProductCode = int.Parse(commentSections[2]),
                };

                commentList.Add(parsedComment);
            }
            return commentList;
        }

        public List<Comment> GetCommentsForProduct(int productCode)
        {
            if(productCode == 0)
            {
                return null;
            }

            var allComments = ParseComments();

            // Return all comments where the productcode matches the provided product code
            //return allComments.Where(c => c.ProductCode == productCode).ToList();

            // Shouldn't be using this anymore, so 'disabling' this
            return allComments;

        }

        public void AddComment(Comment comment, string sessionId)
        {
            string wwwRootPath = _hostingEnvironment.WebRootPath;

            var existingComments = ParseComments();

            int newID = 1;

            if (existingComments.Count != 0)
            {
                newID = existingComments.OrderByDescending(c => c.CommentId).FirstOrDefault().CommentId + 1;
            }

            //string commentLine = $"{newID},{comment.CommentText},{comment.ProductCode}";
			string commentLine = $"{newID},{comment.CommentText},{comment.ProductId}";

			File.AppendAllLines(wwwRootPath + "\\data\\Comments.csv", new string[] { commentLine });

        }

        public bool EditComment(Comment updatedComment)
        {
            string wwwRootPath = _hostingEnvironment.WebRootPath;

            var existingComments = ParseComments();

            bool exists = false;

            foreach (var comment in existingComments)
            {
                if (comment.CommentId == updatedComment.CommentId)
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                Comment oldComment = existingComments.Where(c => c.CommentId == updatedComment.CommentId).FirstOrDefault();

                // find and remove the old comment
                int commentIndex = existingComments.IndexOf(oldComment);

                existingComments.RemoveAt(commentIndex);

                // insert the updated comment in the same list position
                existingComments.Insert(commentIndex, updatedComment);

                string[] comments = existingComments.Select(c => c.ToCSVString()).ToArray();

                File.WriteAllLines(wwwRootPath + "\\data\\Comments.csv", comments);
                return true;
            }

            return false;

        }

        public Comment GetSingleComment(int commentId)
        {
            var comments = ParseComments();

            return comments.Where(c => c.CommentId == commentId).FirstOrDefault();
        }

        public bool DeleteComment(int commentId)
        {
            string wwwRootPath = _hostingEnvironment.WebRootPath;

            var existingComments = ParseComments();

            bool exists = false;

            foreach (var comment in existingComments)
            {
                if (comment.CommentId == commentId)
                {
                    exists = true;
                }
            }

            if (exists)
            {
                Comment oldComment = existingComments.Where(c => c.CommentId == commentId).FirstOrDefault();

                existingComments.Remove(oldComment);

                string[] comments = existingComments.Select(c => c.ToCSVString()).ToArray();

                File.WriteAllLines(wwwRootPath + "\\data\\Comments.csv", comments);
                return true;
            }

            return false;
        }
        #endregion
    }
}
