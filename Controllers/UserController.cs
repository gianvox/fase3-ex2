public class UserController {
    public User registerUser(){

        var user = new User {
            userId = 0,
            login = "carlos.bom",
            passwordHash = "5f4dcc3b5aa765d61d8327deb882cf99",
            isLoggedIn = false
        };

        return user;
    }
}