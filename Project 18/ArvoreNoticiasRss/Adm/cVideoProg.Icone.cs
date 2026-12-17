public string Icone
{
    get
    {
        switch (Tipo)
        {
            case 1:
                if (ImageUtil.IsImagem(Nome))
                    return "fas fa-image";
                else if (Misc.IsRSSPadrao(VideoId))
                    return "fas fa-rss-square";
                else
                    return "fas fa-video";

            case 2:
            case 5:
            case 27:
                return "fas fa-rss-square";

            case 3:
                return "fas fa-dollar-sign";

            case 18:
                return icone;

            case 19:
            case 24:
                return "fab fa-instagram";

            default:
                return string.Empty;
        }
    }
}
