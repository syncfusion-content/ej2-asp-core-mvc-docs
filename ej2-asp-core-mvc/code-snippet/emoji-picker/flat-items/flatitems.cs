public ActionResult Index()
{
    List<EmojiPickerItem> items = new List<EmojiPickerItem>();
    items.Add(new EmojiPickerItem { Value = "👍", Name = "thumbs up", Keywords = new string[] { "like", "yes" } });
    items.Add(new EmojiPickerItem { Value = "❤️", Name = "red heart", Keywords = new string[] { "love" } });
    items.Add(new EmojiPickerItem { Value = "😂", Name = "face with tears of joy", Keywords = new string[] { "laugh" } });
    items.Add(new EmojiPickerItem { Value = "😮", Name = "face with open mouth", Keywords = new string[] { "wow", "surprise" } });
    items.Add(new EmojiPickerItem { Value = "😢", Name = "crying face", Keywords = new string[] { "sad" } });
    items.Add(new EmojiPickerItem { Value = "🎉", Name = "party popper", Keywords = new string[] { "celebrate", "tada" } });
    ViewBag.Items = items;
    return View();
}
