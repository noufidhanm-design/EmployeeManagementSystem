
import { useState } from "react";
import { login } from "../services/AuthService";
import { useNavigate } from "react-router-dom";

function Login() {

    const navigate = useNavigate();

    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [errors, setErrors] = useState({});

    const handleSubmit = async (e) => {
        e.preventDefault();

        const validationErrors = {};

        if (!username.trim()) {
            validationErrors.username = "Username is required";
        }

        if (!password.trim()) {
            validationErrors.password = "Password is required";
        }

        if (Object.keys(validationErrors).length > 0) {
            setErrors(validationErrors);
            return;
        }

        const loginData = {
            username: username,
            password: password
        };

        try {
            const response = await login(loginData);

            localStorage.setItem("token", response.data.token);

            alert("Login successful");

            navigate("/dashboard");

      //      const response = await login(loginData);

      //      console.log("Login successful:", response);

      ///*      alert("Login successful");*/

      //      navigate("/dashboard");

        }
        catch (error) {

            console.error(error);

            alert("Username or Password is incorrect");
        }
    };

    return (
        <div
            className="d-flex justify-content-center align-items-center"
            style={{
                minHeight: "100vh",
                backgroundColor: "#f5f7fa"
            }}
        >

            <div
                className="card shadow border-0"
                style={{ width: "380px" }}
            >

                <div className="card-body p-4">

                    <h3 className="text-center mb-4">
                        HRMS Login
                    </h3>

                    <form onSubmit={handleSubmit}>

                        {/* Username */}

                        <div className="mb-3">

                            <label className="form-label">
                                Username
                                <span className="text-danger">*</span>
                            </label>

                            <input
                                type="text"
                                className="form-control"
                                name="username"
                                placeholder="Enter username"
                                style={{ height: "42px" }}
                                value={username}
                                onChange={(e) => setUsername(e.target.value)}
                            />

                            {errors.username && (
                                <small className="text-danger">
                                    {errors.username}
                                </small>
                            )}

                        </div>


                        {/* Password */}

                        <div className="mb-4">

                            <label className="form-label">
                                Password
                                <span className="text-danger">*</span>
                            </label>

                            <input
                                type="password"
                                className="form-control"
                                name="password"
                                placeholder="Enter password"
                                style={{ height: "42px" }}
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                            />

                            {errors.password && (
                                <small className="text-danger">
                                    {errors.password}
                                </small>
                            )}

                        </div>


                        {/* Login Button */}

                        <button
                            type="submit"
                            className="btn btn-primary w-100"
                        >
                            Login
                        </button>
                        {/* Forgot Password */}
                        <button
                            type="button"
                            className="btn btn-link w-100 mt-2"
                            onClick={() => navigate("/forgot-password")}
                        >
                            Forgot Password?
                        </button>

                        {/* Register */}
                        <button
                            type="button"
                            className="btn btn-link w-100 mt-2"
                            onClick={() => navigate("/register")}
                        >
                            Don't have an account? Register
                        </button>

                    </form>

                </div>

            </div>

        </div>
    );
}

export default Login;

