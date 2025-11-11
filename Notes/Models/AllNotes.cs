using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notes.Models;

internal class AllNotes
{
    public ObservableCollection<Notes> Notes { get; set; } = new ObservableCollection<Notes>();


    public AllNotes()
    {
        LoadNotes();
    }

    public void LoadNotes()
    {
        Notes.Clear();

        // Get the folder where the notes are stored.
        string appDataPath = FileSystem.AppDataDirectory;

        // Use Linq extensions to load the *.notes.txt files.
        IEnumerable<Notes> notes = Directory

        // Select the file names from the directory.
        .EnumerateFiles(appDataPath, "*.notes.txt")

       .Select(filename => new Notes()

       {
           Filename = filename,
           Text = File.ReadAllText(filename),
           Date = File.GetLastWriteTime(filename)
       })

       .OrderBy(note => note.Date);
        foreach (Notes note in notes)
            Notes.Add(note);

    }




    
}