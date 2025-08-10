# PO Localization demo

- Localization files are located in `Localization` directory
- Use Poedit or similar app to edit the localization files

To extract the strings from the codebase, use [OrchardCoreContrib.PoExtractor](https://github.com/OrchardCoreContrib/OrchardCoreContrib.PoExtractor) tool by invoking the tool with arguments:

```sh
extractpo path/to/PoLocalizationDemo path/to/PoLocalizationDemo/Localization/ -s translations.pot -t Razor
```

To update translation files based on the generated template, use either `msgmerge` tool or Poedit. If using Poedit, open the `.po` file and choose `Translation -> Update from POT file` option in the menu to update the translation file with the generated strings.