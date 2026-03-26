using System;

namespace MainApp;

public class PhotoBook
{
    int NumPages;
    public int GetNumberPages()
    {
        return NumPages;
    }
    public PhotoBook(int pages)
    {
        NumPages = pages;
    }

    public PhotoBook()
    {
    }
}
