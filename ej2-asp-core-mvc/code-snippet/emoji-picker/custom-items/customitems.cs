public ActionResult Index()
{
    List<EmojiPickerItem> items = new List<EmojiPickerItem>();
    items.Add(new EmojiPickerItem { Value = "😀", Name = "grinning face", Keywords = new string[] { "smile", "happy" }, GroupBy = "Smileys & People" });
    items.Add(new EmojiPickerItem { Value = "😂", Name = "face with tears of joy", Keywords = new string[] { "laugh", "lol" }, GroupBy = "Smileys & People" });
    items.Add(new EmojiPickerItem { Value = "😍", Name = "smiling face with heart-eyes", Keywords = new string[] { "love" }, GroupBy = "Smileys & People" });
    items.Add(new EmojiPickerItem { Value = "🤔", Name = "thinking face", Keywords = new string[] { "hmm", "think" }, GroupBy = "Smileys & People" });
    items.Add(new EmojiPickerItem { Value = "🐶", Name = "dog face", Keywords = new string[] { "pet", "puppy" }, GroupBy = "Animals & Nature" });
    items.Add(new EmojiPickerItem { Value = "🐱", Name = "cat face", Keywords = new string[] { "pet", "kitten" }, GroupBy = "Animals & Nature" });
    items.Add(new EmojiPickerItem { Value = "🌵", Name = "cactus", Keywords = new string[] { "plant", "desert" }, GroupBy = "Animals & Nature" });
    items.Add(new EmojiPickerItem { Value = "🍕", Name = "pizza", Keywords = new string[] { "food", "slice" }, GroupBy = "Food & Drink" });
    items.Add(new EmojiPickerItem { Value = "☕", Name = "hot beverage", Keywords = new string[] { "coffee", "tea" }, GroupBy = "Food & Drink" });
    items.Add(new EmojiPickerItem { Value = "🎂", Name = "birthday cake", Keywords = new string[] { "birthday", "party" }, GroupBy = "Food & Drink" });
    ViewBag.Items = items;
    return View();
}
