using NoteAPI.Models;

namespace NotesAPI.Services
{
    public static class GenerateId
    {
        public static int GetId()
        {
            Random random = new Random();

            return random.Next(00000, 100000);
        }

        public static bool CheckUniqueId(int id, List<User> users)
        {
            foreach (User user in users)
            {
                if (user.Id == id)
                {
                    return false;
                }

            }

            return true;

        }
    }
}
