import {
    CompositePropagator,
    W3CBaggagePropagator,
    W3CTraceContextPropagator,
  } from '@opentelemetry/core';
  import {
    // ConsoleSpanExporter,
    SimpleSpanProcessor,
    SpanProcessor,
    WebTracerProvider,
  } from '@opentelemetry/sdk-trace-web';
  import { ZoneContextManager } from '@opentelemetry/context-zone';
  import { registerInstrumentations } from '@opentelemetry/instrumentation';
  import { getWebAutoInstrumentations } from '@opentelemetry/auto-instrumentations-web';
  import { Resource } from '@opentelemetry/resources';
  import { OTLPTraceExporter } from '@opentelemetry/exporter-trace-otlp-proto';
  
  const FrontendTracer = async () => {  
    const spanProcessors : SpanProcessor[] = [];
    // spanProcessors.push(new SimpleSpanProcessor(new ConsoleSpanExporter()));

    const otelServiceName = import.meta.env.VITE_OTEL_SERVICE_NAME as string;
    const otelExporterEndpoint = import.meta.env.VITE_OTEL_EXPORTER_OTLP_ENDPOINT as string;
    const otelExporterHeaders = parseDelimitedValues(import.meta.env.VITE_OTEL_EXPORTER_OTLP_HEADERS);
    const otelResourceAttrs = parseDelimitedValues(import.meta.env.VITE_OTEL_RESOURCE_ATTRIBUTES);

    if (otelExporterEndpoint) {
      console.log(`Exporting OTEL to ${otelExporterEndpoint}`)
      spanProcessors.push(new SimpleSpanProcessor(new OTLPTraceExporter({ 
        url: `${otelExporterEndpoint}/v1/traces`, 
        headers: otelExporterHeaders 
      })));
    }

    const provider = new WebTracerProvider({
      resource: new Resource({...otelResourceAttrs, 'service.name': otelServiceName }),
      spanProcessors: spanProcessors
    });
  
    const contextManager = new ZoneContextManager();
  
    provider.register({
      contextManager,
      propagator: new CompositePropagator({
        propagators: [
          new W3CBaggagePropagator(),
          new W3CTraceContextPropagator(),
        ],
      }),
    });
  
    registerInstrumentations({
      tracerProvider: provider,
      instrumentations: [
        getWebAutoInstrumentations({
          '@opentelemetry/instrumentation-document-load': { enabled: false },
          '@opentelemetry/instrumentation-user-interaction': { enabled: false },
          '@opentelemetry/instrumentation-fetch': {
            propagateTraceHeaderCorsUrls: /.*/,
            clearTimingResources: true,
            applyCustomAttributesOnSpan(span) {
              span.setAttribute('app.synthetic_request', 'false');
            },
          },
        }),
      ],
    });
  };
  
  export default FrontendTracer;

  function parseDelimitedValues(str: string) {
    const seed : { [key: string]: string } = {};
    const result = str
      .split(";")
      .reduce((p, x) => {
        const parts = x.split("=");
        p[parts[0]] = parts[1];
        return p;
      }, seed);  

    return result;
  }