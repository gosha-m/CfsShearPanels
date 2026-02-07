using TSD.API.Remoting;
using TSD.API.Remoting.Structure;
using TSD.API.Remoting.Document;

namespace CfsShearPanels;

public static class TsdGeneral {
    public static IModel? Model { get; private set; }
    public static IDocument? Document { get; private set; }
    public static IApplication? Application { get; private set; }

    public static async Task<bool> GetFirstModelAsync(int port) {
        if (await ApplicationFactory.ConnectToRunningApplicationAsync(port) is not IApplication app) { WriteLine("no app"); return false; }
        if (await app.GetDocumentAsync() is not IDocument document) { WriteLine("not document"); return false; }
        if (await document.GetModelAsync() is not IModel model) { WriteLine("not model"); return false; }
        (Application, Document, Model) = (app, document, model);
        return true;

    }
    public static async Task<bool> GetModelAsync() {
        List<IApplication> tsdInstances = [.. await ApplicationFactory.GetRunningApplicationsAsync()];

        if (tsdInstances.Count < 1) {
            WriteLine("No running instance of Tekla Structural Designer found!");
            return false;
        }

        // WriteLine(tsdInstances.Count);

        List<(IApplication app, IDocument document, IModel model)> models = [];

        foreach (var instance in tsdInstances) {
            if (await instance.GetDocumentAsync() is not IDocument document) { WriteLine("not document"); continue; }
            if (await document.GetModelAsync() is not IModel model) { WriteLine("not model"); continue; }
            models.Add(new(instance, document, model));
        }

        if (models.Count == 0) { return false; }


        if (!SelectFromMultModels(models, out (IApplication, IDocument, IModel) selection)) { return false; }
        (Application, Document, Model) = selection;

        // WriteLine($"\n{"".PadLeft(40, '-')}\n");
        // WriteLine($"Selected:\n  Application: {Application};\n  Document: {Document.Path};\n  Model:{Model.Id}.");
        return Model is not null;
    }


    private static bool SelectFromMultModels(
            List<(IApplication app, IDocument document, IModel model)> models,
            out (IApplication, IDocument, IModel) result) {
        if (models.Count == 1) {
            result = models[0];
            return true;
        }

        int i = 1;
        foreach (var (_, doc, _) in models) { WriteLine($"{i++}.\n  Document: {doc.Path}"); }
        WriteLine("Select document index (type c for exit)");

        result = new();
        int indexToSelect;
        while (true) {
            string? input = ReadLine();
            if (input is null) { continue; }
            if (input == "c") { return false; }
            if (!int.TryParse(input, out indexToSelect)) { WriteLine("Value must be an integer"); continue; }
            if (--indexToSelect < 0 || indexToSelect >= models.Count) { WriteLine("No such index in list"); continue; }
            break;
        }
        result = models[indexToSelect];
        return true;
    }


}
