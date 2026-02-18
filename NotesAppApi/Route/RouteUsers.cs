using NotesAppApi.Abstract;

namespace NotesAppApi.Route
{
    public static class RouteUsers
    {
        public static void EndpointsUsers(this IEndpointRouteBuilder app) {
            var userGroup = app.MapGroup("/user");
            userGroup.MapPost("/registration", CreateUser);
            userGroup.MapDelete("/delete/{id}", DeleteUser);
            userGroup.MapGet("/{id}", GetUserById);
            userGroup.MapGet("/all", GetAllUsers);
            userGroup.MapGet("/login", Login);
            userGroup.MapGet("/logout", Logout);
        }

        private static IResult Logout(IUserRepository userRepository)
        {
            userRepository.Logout();
            return Results.Ok();
        }

        private static IResult Login(string name,IUserRepository userRepository)
        {
            //Логин не уникальная штука.
            userRepository.Login(name);
            return Results.Ok();
        }

        private static IResult GetAllUsers(IUserRepository userRepository)
        {
            return Results.Ok(userRepository.GetAllUsers());
        }

        private static IResult GetUserById(int id, IUserRepository userRepository) {
            return Results.Ok(userRepository.GetUserById(id));
        }

        private static IResult CreateUser(string name, IUserRepository userRepository)
        {
            return Results.Ok(userRepository.CreateUser(name));
        }

        private static IResult DeleteUser(int id,IUserRepository userRepository)
        {
            userRepository.DeleteUser(id);
            return Results.Ok();
        }
    }
}