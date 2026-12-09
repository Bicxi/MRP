using System;
using System.Collections.Generic;
using System.Text;

namespace FHTW.Swen1.MRP;

public sealed class Rating : Atom<Rating>, IAtom, _IAtom
{
    private int _id;
    public Rating() { }
    protected override object _ObjectID
    {
        get { return _id; }
        set { _id = Convert.ToInt32(value); }
    }
    public int UserId { get; set; }
    public int MediaId { get; set; }
    public int Stars { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}