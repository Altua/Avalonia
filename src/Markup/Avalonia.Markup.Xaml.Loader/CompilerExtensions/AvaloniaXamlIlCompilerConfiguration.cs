using Avalonia.Markup.Xaml.XamlIl.CompilerExtensions.Transformers;
using XamlX.Transform;
using XamlX.TypeSystem;

namespace Avalonia.Markup.Xaml.XamlIl.CompilerExtensions
{
    class AvaloniaXamlIlCompilerConfiguration : TransformerConfiguration
    {
        private AvaloniaXamlIlWellKnownTypes? _avaloniaTypes;

        public XamlIlClrPropertyInfoEmitter ClrPropertyEmitter { get; }
        public XamlIlPropertyInfoAccessorFactoryEmitter AccessorFactoryEmitter { get; }
        public XamlIlTrampolineBuilder TrampolineBuilder { get; }

        // Resolving these scans every referenced assembly, so all documents in a compilation share one instance.
        public AvaloniaXamlIlWellKnownTypes AvaloniaTypes => _avaloniaTypes ??= new AvaloniaXamlIlWellKnownTypes(this);

        public AvaloniaXamlIlCompilerConfiguration(
            IXamlTypeSystem typeSystem,
            IXamlAssembly? defaultAssembly,
            XamlLanguageTypeMappings typeMappings,
            XamlXmlnsMappings? xmlnsMappings,
            XamlValueConverter? customValueConverter,
            XamlIlClrPropertyInfoEmitter clrPropertyEmitter,
            XamlIlPropertyInfoAccessorFactoryEmitter accessorFactoryEmitter,
            XamlIlTrampolineBuilder trampolineBuilder,
            IXamlIdentifierGenerator? identifierGenerator,
            XamlDiagnosticsHandler? diagnosticsHandler)
            : base(typeSystem, defaultAssembly, typeMappings, xmlnsMappings, customValueConverter, identifierGenerator, diagnosticsHandler)
        {
            ClrPropertyEmitter = clrPropertyEmitter;
            AccessorFactoryEmitter = accessorFactoryEmitter;
            TrampolineBuilder = trampolineBuilder;
            AddExtra(ClrPropertyEmitter);
            AddExtra(AccessorFactoryEmitter);
            AddExtra(TrampolineBuilder);
        }
    }
}
