static void main(string[] args)
{
      List<Post> posts = new List<Post>();
 
      Post post1 = new Post {Title = "post green", Description = "Description red"}; 
      Post post2 = new Post {Title = "post 2", Description = "Description red2"}; 
      Post post3 = new Post {Title = "post 3", Description = "Description red3"}; 
      Post post4 = new Post {Title = "post 4", Description = "Description red4"}; 
      Post post5 = new Post {Title = "post 5", Description = "Description red5"}; 

      foreach (var coment in post1.Comment)
    {
        Console.WriteLine(comment);
    }
      Console.ReadKey();


}