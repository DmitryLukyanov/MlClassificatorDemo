using MlClassificator.Services;

namespace MlClassificatorDemo.Tests
{
    public class UnitTests
    {
        private readonly static List<ErrorSample> __trainingData = new List<ErrorSample>
        {
            new("A task was canceled.", "ApplicationError"),
            new("An element with the same key already exists.", "ApplicationError"),
            new("ArgumentNullException: 'connectionString'", "ApplicationError"),
            new("Attempted to divide by zero.", "ApplicationError"),
            new("Attempted to read past the end of the stream.", "ApplicationError"),
            new("Cannot access a disposed object.", "ApplicationError"),
            new("Cannot access a disposed object: 'FileStream'.", "ApplicationError"),
            new("Cannot add null to this collection.", "ApplicationError"),
            new("Collection was modified; enumeration operation may not execute.", "ApplicationError"),
            new("Coroutine was canceled.", "ApplicationError"),
            new("Cursor position is out of range.", "ApplicationError"),
            new("Feature is not supported on this platform.", "ApplicationError"),
            new("FormatException: Could not parse DateTime from '2025-13-40'", "ApplicationError"),
            new("Formatter threw an exception while converting value.", "ApplicationError"),
            new("Guard clause violated: value must not be default.", "ApplicationError"),
            new("Header value is invalid or malformed.", "ApplicationError"),
            new("Index must be within the bounds of the collection.", "ApplicationError"),
            new("Index was outside the bounds of the array.", "ApplicationError"),
            new("Input string was not in a correct format for integer parsing.", "ApplicationError"),
            new("Input string was not in a correct format.", "ApplicationError"),
            new("Invalid data contract type mapping.", "ApplicationError"),
            new("Invalid enum value supplied.", "ApplicationError"),
            new("InvalidOperationException: Collection was modified; enumeration operation may not execute.", "ApplicationError"),
            new("Invariant failed: unexpected state reached.", "ApplicationError"),
            new("NotSupportedException: Stream does not support seeking.", "ApplicationError"),
            new("NullReferenceException: Object reference not set to an instance of an object", "ApplicationError"),
            new("Object reference not set to an instance of an object.", "ApplicationError"),
            new("One or more errors occurred.", "ApplicationError"),
            new("Operation is not valid due to the current state of the object.", "ApplicationError"),
            new("Parameter 'count' must be greater than zero.", "ApplicationError"),
            new("Parameter name: source sequence is empty.", "ApplicationError"),
            new("Random number generator not seeded properly.", "ApplicationError"),
            new("Sequence contains more than one matching element.", "ApplicationError"),
            new("Sequence contains no elements", "ApplicationError"),
            new("Specified argument was out of the range of valid values.", "ApplicationError"),
            new("The given key 'userId' was not present in the dictionary.", "ApplicationError"),
            new("The method or operation is not implemented.", "ApplicationError"),
            new("The source IQueryable doesn't implement IAsyncQueryProvider.", "ApplicationError"),
            new("The specified cast is not valid.", "ApplicationError"),
            new("The system cannot find the file specified (0x2).", "ApplicationError"),
            new("This operation is not supported.", "ApplicationError"),
            new("Value cannot be null. (Parameter 'source')", "ApplicationError"),

            new("Circular reference detected in configuration.", "ConfigurationError"),
            new("Configuration system failed to initialize.", "ConfigurationError"),
            new("Configuration value for 'featureFlags:Beta' must be boolean.", "ConfigurationError"),
            new("Environment variable 'API_KEY' is not set.", "ConfigurationError"),
            new("Environment variable 'CONNECTION_STRING' is not set.", "ConfigurationError"),
            new("Invalid configuration value for key 'retryCount'.", "ConfigurationError"),
            new("Invalid configuration value for key 'timeout'.", "ConfigurationError"),
            new("Missing configuration section: 'connectionStrings'.", "ConfigurationError"),
            new("Missing configuration section: 'logging'.", "ConfigurationError"),
            new("One or more configuration errors occurred.", "ConfigurationError"),
            new("Secure configuration store is unavailable.", "ConfigurationError"),
            new("Unrecognized configuration provider 'etcd'.", "ConfigurationError"),

            new("Catastrophic failure (E_UNEXPECTED).", "FatalError"),
            new("Critical failure: GC unable to satisfy allocation request.", "FatalError"),
            new("Fatal I/O scheduler failure.", "FatalError"),
            new("Fatal VM error: corrupted heap detected.", "FatalError"),
            new("Kernel signaled fatal error (STATUS_FATAL_APP_EXIT).", "FatalError"),
            new("Native memory allocation failed.", "FatalError"),
            new("OutOfMemoryException", "FatalError"),
            new("OutOfMemoryException while allocating a 100MB buffer.", "FatalError"),
            new("Process aborted: host runtime signaled termination.", "FatalError"),
            new("Process terminated due to unhandled exception.", "FatalError"),
            new("StackOverflowException due to deep recursion.", "FatalError"),
            new("The maximum recursion 128 has been hit.", "FatalError"),
            new("The maximum recursion 32 has been hit.", "FatalError"),
            new("There is not enough memory to continue the execution of the program.", "FatalError"),

            new("Access to the path 'C:\\\\temp\\\\log.txt' is denied.", "FileSystemError"),
            new("Access to the path 'C:\\\\temp\\\\file.txt' is denied.", "FileSystemError"),
            new("Could not find file 'C:\\\\data\\\\settings.json'.", "FileSystemError"),
            new("Could not find file 'C:\\\\temp\\\\missing.json'.", "FileSystemError"),
            new("Directory not found: 'C:\\\\missing\\\\folder'.", "FileSystemError"),
            new("File attribute change not permitted on 'C:\\\\system\\\\kernel.sys'.", "FileSystemError"),
            new("File in use: 'C:\\\\logs\\\\app.log'.", "FileSystemError"),
            new("File move failed from 'C:\\\\a.txt' to 'D:\\\\b.txt'.", "FileSystemError"),
            new("Insufficient disk space at 'C:\\\\temp'.", "FileSystemError"),
            new("Read-only file system: 'D:\\\\backup\\\\snapshot.zip'.", "FileSystemError"),
            new("Sharing violation on path 'C:\\\\temp\\\\cache.db'.", "FileSystemError"),
            new("Symbolic link target does not exist at 'C:\\\\link'.", "FileSystemError"),
            new("The path 'C:\\\\verylong...\\\\file.txt' is too long.", "FileSystemError"),
            new("The path 'D:\\\\very\\\\deep\\\\structure\\\\file.bin' is too long.", "FileSystemError"),
            new("Unable to create directory 'C:\\\\output'.", "FileSystemError"),

            new("A 403 (Forbidden) status code was returned by the server.", "NetworkError"),
            new("403 Forbidden", "SecurityError"),

            new("A 404 (Not Found) status code was returned by the server.", "NetworkError"),
            new("A 500 (Internal Server Error) status code was returned by the server.", "NetworkError"),
            new("A 502 (Bad Gateway) status code was returned by the server.", "NetworkError"),
            new("A connection attempt failed because the connected party did not properly respond.", "NetworkError"),
            new("An error occurred while sending the request (HTTP/2 stream error).", "NetworkError"),
            new("An error occurred while sending the request.", "NetworkError"),
            new("DNS lookup timed out for 'cache01'.", "NetworkError"),
            new("HttpRequestException: Name or service not known", "NetworkError"),
            new("Name or service not known.", "NetworkError"),
            new("Proxy authentication required.", "NetworkError"),
            new("SocketException: Connection reset by peer", "NetworkError"),
            new("SocketException: Connection reset by peer.", "NetworkError"),
            new("TLS handshake failed.", "NetworkError"),
            new("The remote host forcibly closed an existing connection.", "NetworkError"),
            new("Unable to resolve host 'api.example.com'.", "NetworkError"),

            new("An attempt was made to load a program with an incorrect format (x86 vs x64).", "RuntimeError"),
            new("An attempt was made to load a program with an incorrect format.", "RuntimeError"),
            new("Assembly 'Utilities' not found.", "RuntimeError"),
            new("Could not load file or assembly 'BusinessLogic, Version=1.0.0.0'.", "RuntimeError"),
            new("Dynamic method invocation failed due to missing binder.", "RuntimeError"),
            new("Field not found: 'Int32 Count'.", "RuntimeError"),
            new("Interface method implementation not found.", "RuntimeError"),
            new("JIT compilation failed for 'Compute()'.", "RuntimeError"),
            new("Method not found: 'Task Api.CallAsync()'.", "RuntimeError"),
            new("Method not found: 'void Foo.Do()'.", "RuntimeError"),
            new("PInvoke DLL 'libssl' could not be loaded.", "RuntimeError"),
            new("PInvoke DLL 'xyz' could not be loaded.", "RuntimeError"),
            new("Reflection: member 'Id' not found on type 'User'.", "RuntimeError"),
            new("Type 'Foo.Bar' in assembly 'Foo' could not be loaded.", "RuntimeError"),
            new("Type 'MyApp.Services.Worker' in assembly 'MyApp.Core' could not be loaded.", "RuntimeError"),
            new("Type initializer for 'ConfigLoader' threw an exception.", "RuntimeError"),

            new("Avro deserialization failed: unknown schema type.", "SerializationError"),
            new("BSON document is truncated.", "SerializationError"),
            new("BinaryFormatter failed: version mismatch.", "SerializationError"),
            new("CSV parse error at line 42.", "SerializationError"),
            new("Could not parse the JSON: Unexpected character '}'.", "SerializationError"),
            new("Failed to deserialize XML document: unexpected end of file.", "SerializationError"),
            new("JsonException: Invalid escape sequence in string.", "SerializationError"),
            new("JsonException: The JSON value could not be converted to System.Int32.", "SerializationError"),
            new("Protobuf message ended unexpectedly.", "SerializationError"),
            new("Root element is missing.", "SerializationError"),
            new("XmlException: Data at the root level is invalid.", "SerializationError"),
            new("YAML parse error: mapping values are not allowed here.", "SerializationError"),

            new("Attempt to send heartbeat timed out.", "TimeoutError"),
            new("Cache fetch timed out under load.", "TimeoutError"),
            new("Database command exceeded timeout of 00:02:00.", "TimeoutError"),
            new("Distributed lock acquisition timed out.", "TimeoutError"),
            new("HTTP/2 ping timed out.", "TimeoutError"),
            new("Semaphore wait timed out.", "TimeoutError"),
            new("Task did not complete within the allotted time.", "TimeoutError"),
            new("The operation has timed out.", "TimeoutError"),
            new("The request timed out after waiting for 30 seconds.", "TimeoutError"),
            new("TimeoutException: The operation timed out after 00:00:30.", "TimeoutError"),
            new("TimeoutException: The operation timed out after 00:01:00.", "TimeoutError"),
            new("gRPC call exceeded deadline.", "TimeoutError"),

            // DatabaseError
            new("SqlException: Invalid column name 'UserName'.", "DatabaseError"),
            new("SqlException: Cannot insert NULL into column 'Email'.", "DatabaseError"),
            new("Transaction rolled back due to deadlock.", "DatabaseError"),
            new("Unique constraint violation: 'UQ_User_Email'.", "DatabaseError"),
            new("Database connection was forcibly closed.", "DatabaseError"),

            // SecurityError
            new("UnauthorizedAccessException: Access to registry key denied.", "SecurityError"),
            new("Invalid token signature detected.", "SecurityError"),
            new("User does not have permission to perform this operation.", "SecurityError"),
            new("Authentication failed: invalid username or password.", "SecurityError"),
            new("Access denied: API key is missing or invalid.", "SecurityError"),
            new("JWT token.", "SecurityError"),

            // UIError
            new("Control cannot be modified from a thread other than the UI thread.", "UIError"),
            new("WinForms control handle is not created.", "UIError"),
            new("Invalid visual state transition.", "UIError"),
            new("WPF binding error: Cannot find source for binding with reference 'DataContext'.", "UIError"),
            new("Invalid XAML markup: unexpected attribute 'FontWeigth'.", "UIError"),
            new("Cannot perform this operation because the calling thread is not the UI thread.", "UIError"),

            // ThreadingError
            new("ThreadAbortException: Thread was being aborted.", "ThreadingError"),
            new("Deadlock detected on thread 12.", "ThreadingError"),
            new("BackgroundWorker is already running.", "ThreadingError"),
            new("InvalidOperationException: TaskScheduler has been disposed.", "ThreadingError"),
            new("Semaphore full release attempted.", "ThreadingError"),
        };

        [Theory]
        [InlineData("Invalid column name Age", "DatabaseError")]
        [InlineData("Object reference not set to an instance of object", "ApplicationError")]
        [InlineData("InvalidOperationException: sequence contains no elements", "ApplicationError")]
        [InlineData("Parameter 'offset' must be non-negative.", "ApplicationError")]
        [InlineData("NotSupportedException: Operation is not supported on this platform.", "ApplicationError")]

        [InlineData("Configuration key 'App:Mode' is missing.", "ConfigurationError")]
        [InlineData("Invalid configuration value for 'cache:size': expected integer.", "ConfigurationError")]
        [InlineData("Failed to bind configuration section 'MongoDB'.", "ConfigurationError")]
        [InlineData("Environment variable 'JWT_SECRET' is empty.", "ConfigurationError")]

        [InlineData("OutOfMemoryException while allocating 262144 bytes.", "FatalError")]
        [InlineData("Process terminated. Unable to initialize the JIT compiler.", "FatalError")]
        [InlineData("StackOverflowException in 'Evaluate()' due to infinite recursion.", "FatalError")]
        [InlineData("Fatal error: CLR detected an invalid program.", "FatalError")]

        [InlineData("Access to the path 'C:\\\\windows\\\\system32\\\\drivers\\\\etc\\\\hosts' is denied.", "FileSystemError")]
        [InlineData("Could not find file 'D:\\\\data\\\\cache.db'.", "FileSystemError")]
        [InlineData("DirectoryNotFoundException: '/var/log/myapp' does not exist.", "FileSystemError")]
        [InlineData("The file name 'C:\\\\very\\\\deep\\\\path\\\\file.name' is too long.", "FileSystemError")]

        [InlineData("HttpRequestException: 503 (Service Unavailable)", "NetworkError")]
        [InlineData("SocketException (10060): A connection attempt failed.", "NetworkError")]
        [InlineData("The SSL connection could not be established, see inner exception.", "NetworkError")]
        [InlineData("Name resolution failure for host 'db.internal'.", "NetworkError")]

        [InlineData("FileLoadException: Could not load file or assembly 'Newtonsoft.Json'.", "RuntimeError")]
        [InlineData("TypeInitializationException: The type initializer for 'Settings' threw an exception.", "RuntimeError")]
        [InlineData("MissingMethodException: .ctor() not found on 'MyType'.", "RuntimeError")]
        [InlineData("BadImageFormatException: Could not load file or assembly (wrong architecture).", "RuntimeError")]

        [InlineData("JSON parse error: Unexpected token at position 12.", "SerializationError")]
        [InlineData("XmlException: Unexpected end of content while loading document.", "SerializationError")]
        [InlineData("System.Text.Json: The JSON value could not be converted to Int32.", "SerializationError")]
        [InlineData("Protobuf deserialization failed: invalid wire type.", "SerializationError")]

        [InlineData("Operation timed out after 00:00:05 waiting for response.", "TimeoutError")]
        [InlineData("Database read timed out.", "TimeoutError")]
        [InlineData("The request was canceled due to timeout.", "TimeoutError")]
        [InlineData("SemaphoreSlim.WaitAsync timed out.", "TimeoutError")]

        [InlineData("SqlException: Timeout expired. The timeout period elapsed prior to completion.", "DatabaseError")]
        [InlineData("SqlException: Cannot insert duplicate key row in object 'dbo.Users'.", "DatabaseError")]
        [InlineData("NpgsqlException: 23503 foreign key violation on table orders.", "DatabaseError")]
        [InlineData("MongoWriteException: E11000 duplicate key error collection: app.users", "DatabaseError")]

        [InlineData("Authentication failed because the remote party has closed the transport stream.", "SecurityError")]
        [InlineData("403 Forbidden: Access is denied.", "SecurityError")]
        [InlineData("Invalid audience in JWT token.", "SecurityError")]
        [InlineData("CSRF validation failed.", "SecurityError")]

        [InlineData("Cannot perform this operation because the calling thread is not the UI thread.", "UIError")]
        [InlineData("Dispatcher has shut down; cannot invoke on UI thread.", "UIError")]
        [InlineData("WPF binding error: 'UserName' property not found on 'DataContext'.", "UIError")]
        [InlineData("Invalid XAML: 'Grid.Row' is not a valid attached property here.", "UIError")]

        [InlineData("TaskCanceledException: The operation was canceled.", "ApplicationError")]
        [InlineData("Deadlock detected while waiting on Monitor.", "ThreadingError")]
        [InlineData("ThreadPool starvation detected.", "ThreadingError")]
        [InlineData("InvalidOperationException: SynchronizationContext is null.", "ThreadingError")]

        public void Classificator_should_correctly_classify_errors(string message, string expectedLabel)
        {
            var predicated = MlService.PredicLabel(__trainingData, new ErrorSample(message, ""), score: 0.7f);

            Assert.Equal(expectedLabel, predicated, ignoreCase: true);
        }
    }
}
