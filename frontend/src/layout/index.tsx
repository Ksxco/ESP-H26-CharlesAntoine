import { Box, CssBaseline } from "@mui/material";
import { styled, ThemeProvider } from "@mui/material/styles";
import AppBarCustom from "./appbar";
import theme from "./theme";

interface LayoutProps {
    children: React.ReactNode;
}

const Main = styled('main')({});

export const Layout = ({ children }: LayoutProps) => {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Main sx={{ mt: 0, backgroundColor: 'background.default', minHeight: '100vh' }}>
        <AppBarCustom />
        <Box sx={theme => theme.mixins.toolbar} />
        {children}
      </Main>
    </ThemeProvider>
  );
};